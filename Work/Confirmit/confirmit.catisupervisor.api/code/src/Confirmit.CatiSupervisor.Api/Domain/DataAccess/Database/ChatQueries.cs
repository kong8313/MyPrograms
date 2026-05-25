using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class ChatQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public ChatQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<int?> GetLastSeenMessageId(int companyId, string personName, int chatId)
        {
            var query = @"SELECT LastReadMessageId
                        FROM BvConversationToSupervisor
                        WHERE SupervisorName = @PersonName and ConversationId = @ChatId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<int?>(query, new { PersonName = personName, ChatId = chatId });
            }
        }

        public async Task<IEnumerable<ChatMessageData>> GetChatMessages(int companyId, string personName, int chatId)
        {
            var query = @"SELECT Messages.Id, Date, Body, SenderFullName, CASE WHEN (SenderId = @PersonName) THEN 1 ELSE 0 END AS IsSenderSelf 
                        FROM BvConversationMessages AS Messages
                        JOIN BvConversations ON Messages.ConversationId = BvConversations.Id
                        WHERE BvConversations.Id = @ChatId
						ORDER BY Date ASC";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryAsync<ChatMessageData>(query, new { ChatId = chatId, PersonName = personName });
            }
        }

        public async Task<IEnumerable<ChatMessageData>> GetChatMessagesAfterSpecific(int companyId, string personName, int chatId, int specificMessageId)
        {
            var query = @"SELECT Messages.Id, Date, Body, SenderFullName, CASE WHEN (SenderId = @PersonName) THEN 1 ELSE 0 END AS IsSenderSelf 
                        FROM BvConversationMessages AS Messages
                        JOIN BvConversations ON Messages.ConversationId = BvConversations.Id 
                        WHERE BvConversations.Id = @ChatId AND Messages.Id > @SpecificMessageId
						ORDER BY Date ASC";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryAsync<ChatMessageData>(query, new { ChatId = chatId, PersonName = personName, SpecificMessageId = specificMessageId });
            }
        }

        public async Task<IEnumerable<ChatPreviewData>> GetChatsWithLastMessage(int companyId, string personName, int callCenterId)
        {
            var query = @"
                    WITH LastMessagesFromChats AS
                        (
                            SELECT TOP 1 WITH TIES Id, ConversationId, Body, [Date] 
                            FROM BvConversationMessages 
		                    ORDER BY ROW_NUMBER() OVER (PARTITION BY ConversationId ORDER BY [Date] DESC) 
                        ),
                         FirstMessagesFromChat AS
                        (
                            SELECT TOP 1 WITH TIES ConversationId, SenderType, [Date] 
                            FROM BvConversationMessages 
		                    ORDER BY ROW_NUMBER() OVER (PARTITION BY ConversationId ORDER BY [Date] ASC) 
                        ),
						IsWaitingResponseFromSupervisor AS 
						( 
						SELECT ConversationId, CASE 
						WHEN EXISTS (SELECT 1 FROM BvConversationMessages WHERE SenderType = 1 AND Messages.ConversationId = BvConversationMessages.ConversationId) 
						AND NOT EXISTS (SELECT 1 FROM BvConversationMessages WHERE SenderType = 0 AND Messages.ConversationId = BvConversationMessages.ConversationId)
                               THEN 1
                               ELSE 0
							   END AS IsWaitingResponseFromSupervisor
						FROM BvConversationMessages as Messages
						GROUP BY ConversationId
						)

						SELECT Chats.Id AS ChatId, TitleForSupervisor AS ChatTitle, LastMessagesFromChats.Date, LastMessagesFromChats.Body, FirstMessagesFromChat.Date AS ChatCreationDate, FirstMessagesFromChat.SenderType as CreatorType, IsWaitingResponseFromSupervisor, Resolved as IsResolved,
                        (SELECT CASE
                            WHEN IsSubscribed <> 1 THEN 1
	                        WHEN LastReadMessageId <> LastMessagesFromChats.Id then 0
                            ELSE 1
                        END FROM BvConversationToSupervisor WHERE SupervisorName = @PersonName and ConversationId = Chats.Id ) AS IsSeen

						FROM BvConversations Chats
						JOIN LastMessagesFromChats ON LastMessagesFromChats.ConversationId = Chats.Id
						JOIN FirstMessagesFromChat ON FirstMessagesFromChat.ConversationId = Chats.Id
						JOIN IsWaitingResponseFromSupervisor ON IsWaitingResponseFromSupervisor.ConversationId = Chats.Id

						WHERE CallCenterId = @CallCenterId
                        ORDER BY LastMessagesFromChats.Id DESC";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryAsync<ChatPreviewData>(query, new { CallCenterId = callCenterId, PersonName = personName });
            }
        }

        public async Task<ChatInfo> GetChatCreationInfo(int companyId, int chatId)
        {
            var query = @"SELECT TOP 1 [SenderType] as CreatorType, [Date] as CreationDate
                        FROM BvConversations Chats 
                        JOIN BvConversationMessages Messages on Messages.ConversationId = Chats.Id
                        WHERE Chats.Id = @ChatId
                        ORDER BY [Date] ASC";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleAsync<ChatInfo>(query, new { ChatId = chatId });
            }
        }

        public async Task<int> CreateChat(int companyId, int interviewerId, string titleForSupervisor, int callCenterId)
        {
            var query = @"INSERT INTO BvConversations (TitleForSupervisor, CallCenterId) VALUES(@TitleForSupervisor, @CallCenterId);
                            SELECT CAST(SCOPE_IDENTITY() AS int)";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleAsync<int>(query, new { TitleForSupervisor = titleForSupervisor, InterviewerId = interviewerId, CallCenterId = callCenterId });
            }
        }

        public async Task<int> GetNotSeenMessageCount(int companyId, string supervisorName, int callCenterId)
        {
            var query = @"
                    SELECT SUM(unreadMessageCountInChat) 
                    FROM
                        (SELECT COUNT(Messages.ConversationId) AS unreadMessageCountInChat
                        FROM BvConversationToSupervisor AS C2S
                        JOIN BvConversationMessages AS Messages ON C2S.ConversationId = Messages.ConversationId
                        JOIN BvConversations AS Chats ON C2S.ConversationId = Chats.Id
                        WHERE SupervisorName = @PersonName AND IsSubscribed = 1 AND Resolved = 0 AND Messages.Id > C2S.LastReadMessageId AND CallCenterId = @CallCenterId
                        Group By C2S.ConversationId
                    UNION ALL 
                        SELECT COUNT(1) 
                        FROM BvConversations AS Chats
                        WHERE Resolved = 0 
                            AND
                            EXISTS (SELECT 1 FROM BvConversationMessages WHERE SenderType = 1 AND ConversationId = Chats.Id AND CallCenterId = @CallCenterId) 
                            AND 
                            NOT EXISTS (SELECT 1 FROM BvConversationMessages  WHERE SenderType = 0 AND ConversationId = Chats.Id AND CallCenterId = @CallCenterId))
                     AS tbl";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<int>(query, new { CallCenterId = callCenterId, PersonName = supervisorName });
            }
        }

        public async Task MarkAllChatsAsResolved(int companyId, int callCenterId)
        {
            var query = @"UPDATE BvConversations SET Resolved = 1 WHERE CallCenterId=@CallCenterId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query, new { CallCenterId = callCenterId });
            }
        }

        public async Task SetChatResolvedStatus(int companyId, int chatId, bool isResolved)
        {
            var query = @"UPDATE BvConversations SET Resolved = @IsResolved WHERE Id = @ConversationId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query, new { ConversationId = chatId, IsResolved = isResolved });
            }
        }

        public async Task SubscribeSupervisorToConversation(int companyId, string supervisorName, int chatId)
        {
            var query = @"MERGE BvConversationToSupervisor WITH(HOLDLOCK) AS target
                        USING (VALUES (1))
                            AS source (IsSubscribed)
                            ON target.SupervisorName = @PersonName AND target.ConversationId = @ChatId
                        WHEN MATCHED THEN
                            UPDATE
                            SET IsSubscribed = source.IsSubscribed
                        WHEN NOT MATCHED THEN
                            INSERT (SupervisorName, ConversationId, IsSubscribed)
                            VALUES (@PersonName, @ChatId, 1);";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.QueryAsync(query, new { ChatId = chatId, PersonName = supervisorName });
            }
        }

        public async Task AddInterviewerToConversation(int companyId, int interviewerId, int chatId)
        {
            var query = @"INSERT INTO BvConversationToInterviewer(ConversationId, InterviewerId) VALUES(@ConversationId, @InterviewerId);";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.QueryAsync(query, new { ConversationId = chatId, InterviewerId = interviewerId });
            }
        }

        public async Task<int> GetInterviewerIdForChat(int companyId, int chatId)
        {
            var query = @"SELECT InterviewerId FROM BvConversationToInterviewer WHERE ConversationId = @ChatId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<int>(query, new { ChatId = chatId });
            }
        }

        public async Task UpdateReadMessage(int companyId, string personName, int chatId, int newMessageId)
        {
            var query = @"UPDATE BvConversationToSupervisor SET LastReadMessageId = @NewMessageId WHERE ConversationId=@ChatId AND SupervisorName = @PersonName";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.QueryAsync(query, new { PersonName = personName, ChatId = chatId, NewMessageId = newMessageId });
            }
        }

        public async Task<int> AddNewMessage(int companyId, string personName, int chatId, string message, string senderFullName)
        {
            var query = @"INSERT INTO BvConversationMessages (ConversationId, Date, Body, SenderType, SenderId, SenderFullName)
                            OUTPUT INSERTED.Id
		                    VALUES(@ChatId, GETUTCDATE(), @Message, @SenderType, @PersonName, @SenderFullName);";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<int>(query, new { PersonName = personName, ChatId = chatId, SenderType = 0, SenderFullName = senderFullName, Message = message });
            }
        }

        public async Task MarkMessageAsSeen(int companyId, string personName, int chatId, int messageId)
        {
            var query = @"MERGE BvConversationToSupervisor WITH(HOLDLOCK) AS target
                        USING (VALUES (1))
                            AS source (IsSubscribed)
                            ON target.SupervisorName = @PersonName AND target.ConversationId = @ChatId
                        WHEN MATCHED THEN
                            UPDATE
                            SET LastReadMessageId = @MessageId
                        WHEN NOT MATCHED THEN
                            INSERT (SupervisorName, ConversationId, LastReadMessageId, IsSubscribed)
                            VALUES (@PersonName, @ChatId, @MessageId, 0);";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.QueryAsync(query, new { PersonName = personName, ChatId = chatId, MessageId = messageId });
            }
        }

        public async Task<IEnumerable<string>> GetSubscribedSupervisorNamesForSpecificChat(int companyId, int chatId)
        {
            var query = @"SELECT [SupervisorName]
                          FROM [dbo].[BvConversationToSupervisor]
			              WHERE [ConversationId] = @ChatId AND [IsSubscribed] = 1";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryAsync<string>(query, new
                {
                    ChatId = chatId
                });
            }
        }
    }
}