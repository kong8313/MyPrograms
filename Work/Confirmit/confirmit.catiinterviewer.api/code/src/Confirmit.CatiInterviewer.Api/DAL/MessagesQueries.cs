using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class MessagesQueries : IMessagesQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public MessagesQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<IEnumerable<ChatMessage>> GetChatMessages(int companyId, int personId, int chatId)
        {
            var query = @"SELECT Messages.Id, Date AS CreateTime, Body, SenderFullName AS Source, CASE WHEN (SenderId = @PersonId) THEN 1 ELSE 0 END AS IsSenderSelf 
                        FROM BvConversationMessages AS Messages
                        JOIN BvConversations on Messages.ConversationId = BvConversations.Id 
                        JOIN BvConversationToInterviewer on BvConversationToInterviewer.ConversationId = BvConversations.Id 
                        WHERE BvConversations.Id = @ChatId and InterviewerId = @PersonId
						ORDER BY Date ASC";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryAsync<ChatMessage>(query, new { PersonId = personId.ToString(), ChatId = chatId });
            }
        }

        public async Task<IEnumerable<ChatMessage>> GetChatMessagesAfterSpecific(int companyId, int personId, int chatId, int specificMessageId)
        {
            var query = @"SELECT Messages.Id, Date AS CreateTime, Body, SenderFullName AS Source, CASE WHEN (SenderId = @PersonId) THEN 1 ELSE 0 END AS IsSenderSelf 
                        FROM BvConversationMessages AS Messages
                        JOIN BvConversations on Messages.ConversationId = BvConversations.Id 
                        JOIN BvConversationToInterviewer on BvConversationToInterviewer.ConversationId = BvConversations.id 
                        WHERE BvConversations.Id = @ChatId AND InterviewerId = @PersonId AND Messages.Id > @SpecificMessageId
						ORDER BY Date ASC";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryAsync<ChatMessage>(query, new { PersonId = personId.ToString(), ChatId = chatId, SpecificMessageId = specificMessageId });
            }
        }

        public async Task<ChatMessage> GetLastOneWayMessage(int companyId, int personId)
        {
            var query = @"SELECT Messages.[Id], [Body], [CreateTime], [SupervisorName] AS Source, [IsSeen]
                          FROM [dbo].[BvMessages] AS Messages INNER JOIN BvMessageToPerson 
			              ON MessageId = Messages.Id WHERE [InterviewerId]=@PersonId ORDER BY [CreateTime] DESC";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryFirstOrDefaultAsync<ChatMessage>(query, new
                {
                    PersonId = personId
                });
            }
        }

        public async Task<int?> GetLastSeenMessageId(int companyId, int personId, int chatId)
        {
            var query = @"SELECT LastReadMessageId
                        FROM BvConversationToInterviewer
                        WHERE InterviewerId = @PersonId and ConversationId = @ChatId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<int?>(query, new { PersonId = personId, ChatId = chatId });
            }
        }

        public async Task<IEnumerable<ChatMessage>> GetOneWayMessagesAfterSpecific(int companyId, int personId, string lastMessageId)
        {
            var query = @"SELECT [Id], [Body], [CreateTime], [SupervisorName] AS Source
                          FROM [dbo].[BvMessages] INNER JOIN BvMessageToPerson 
			              ON MessageId = bvMessages.Id WHERE [InterviewerId]=@PersonId AND [Id] > @LastMessageId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryAsync<ChatMessage>(query, new
                {
                    PersonId = personId,
                    LastMessageId = lastMessageId,
                });
            }
        }

        public async Task<IEnumerable<ChatMessage>> GetOneWayMessages(int companyId, int personId)
        {
            var query = @"SELECT [Id], [Body], [CreateTime], [SupervisorName] AS Source
                          FROM [dbo].[BvMessages] INNER JOIN BvMessageToPerson 
			              ON MessageId = bvMessages.Id WHERE [InterviewerId] = @PersonId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryAsync<ChatMessage>(query, new
                {
                    PersonId = personId
                });
            }
        }

        public async Task<IEnumerable<ChatPreviewData>> GetSubscribedChats(int companyId, int personId)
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
                        )

                    SELECT Chats.Id AS ChatId, LastMessagesFromChats.Date AS CreateTime, 
                    LastMessagesFromChats.Body, FirstMessagesFromChat.SenderType as CreatorType, 
                    FirstMessagesFromChat.Date as ChatCreationDate, 
                    CASE WHEN (BvConversationToInterviewer.LastReadMessageId = LastMessagesFromChats.Id) THEN 1 ELSE 0 END AS IsSeen
                        
                    FROM BvConversations Chats
	                JOIN LastMessagesFromChats ON Chats.Id = LastMessagesFromChats.ConversationId
	                JOIN FirstMessagesFromChat ON Chats.Id = FirstMessagesFromChat.ConversationId
                    JOIN BvConversationToInterviewer ON Chats.Id = BvConversationToInterviewer.ConversationId

                    WHERE InterviewerId = @PersonId
                    ORDER BY CreateTime DESC";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryAsync<ChatPreviewData>(query, new { PersonId = personId });
            }
        }

        public async Task<int> GetOneWayMessagesUnreadCount(int companyId, int personId)
        {
            var query = @"SELECT Count(*)
                          FROM BvMessageToPerson 
                          WHERE [InterviewerId]=@PersonId AND ISNULL([IsSeen], 0) <> 1";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<int>(query, new
                {
                    PersonId = personId
                });
            }
        }

        public async Task<int> GetTwoWayMessagesUnreadCount(int companyId, int personId)
        {
            var query = @"WITH TwoWayMessagesUnreadCount AS
                                (
                                    SELECT COUNT(Messages.ConversationId) AS UnreadMessageCountInChat
                                    FROM BvConversationToInterviewer AS C2I
                                    JOIN BvConversationMessages AS Messages ON C2I.ConversationId = Messages.ConversationId
                                    WHERE InterviewerId = @PersonId AND Messages.Id > ISNULL(C2I.LastReadMessageId, 0 )
                                    Group By C2I.ConversationId
                                )
                        SELECT SUM(UnreadMessageCountInChat) 
                        FROM
	                        ( SELECT * FROM TwoWayMessagesUnreadCount) AS OverallCount";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<int>(query, new
                {
                    PersonId = personId
                });
            }
        }

        public async Task<int> MarkOneWayMessagesAsRead(int companyId, int personId)
        {
            var query = @"UPDATE [dbo].[BvMessageToPerson] SET [IsSeen] = 1 WHERE [InterviewerId]=@PersonId AND ISNULL([IsSeen], 0) <> 1";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteAsync(query, new
                {
                    PersonId = personId
                });
            }
        }

        public async Task MarkTwoWayMessagesAsRead(int companyId, int personId, int chatId, int messageId)
        {
            var query = @"UPDATE BvConversationToInterviewer SET LastReadMessageId=@MessageId WHERE InterviewerId=@PersonId AND ConversationId=@ChatId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.QueryAsync(query, new { PersonId = personId, ChatId = chatId, MessageId = messageId });
            }
        }

        public async Task<bool> CheckInterviewerHasAccessToConversation(int companyId, int personId, int chatId)
        {
            var query = @"SELECT CAST(CASE WHEN EXISTS (SELECT 1 FROM BvConversationToInterviewer WHERE [InterviewerId]=@PersonId AND [ConversationId]=@ChatId) THEN 1 ELSE 0 END AS BIT)";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<bool>(query, new { PersonId = personId, ChatId = chatId });
            }
        }

        public async Task<int> AddNewMessage(int companyId, int personId, int chatId, string senderFullName, string message)
        {
            var query = @"INSERT INTO BvConversationMessages (ConversationId, Date, Body, SenderType, SenderId, SenderFullName)
                            OUTPUT INSERTED.Id
		                    VALUES(@ChatId, GETUTCDATE(), @Message, @SenderType, @PersonId, @SenderFullName)";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<int>(query, new { PersonId = personId, ChatId = chatId, SenderType = 1, SenderFullName = senderFullName, Message = message });
            }
        }

        public async Task UpdateReadMessage(int companyId, int personId, int chatId, int messageId)
        {
            var query = @"UPDATE BvConversationToInterviewer SET LastReadMessageId=@NewMessageId WHERE ConversationId=@ChatId AND InterviewerId=@PersonId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.QueryAsync(query, new { PersonId = personId, ChatId = chatId, NewMessageId = messageId });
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

        public async Task AddInterviewerToConversation(int companyId, int interviewerId, int chatId, int newMessageId)
        {
            var query = @"INSERT INTO BvConversationToInterviewer(ConversationId, InterviewerId, LastReadMessageId) VALUES(@ConversationId, @InterviewerId, @NewMessageId);";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.QueryAsync(query, new { ConversationId = chatId, InterviewerId = interviewerId, NewMessageId = newMessageId });
            }
        }

        public async Task MakeChatUnresolved(int companyId, int chatId)
        {
            var query = @"UPDATE BvConversations SET Resolved = 0 WHERE Id = @ConversationId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query, new
                {
                    ConversationId = chatId
                });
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