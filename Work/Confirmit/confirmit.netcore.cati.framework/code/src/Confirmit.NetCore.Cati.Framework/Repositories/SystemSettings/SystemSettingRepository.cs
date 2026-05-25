using System;
using System.Collections.Generic;
using Confirmit.Databases;
using Confirmit.DataServices.RDataAccess;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Confirmit.NetCore.Cati.Framework.Repositories.SystemSettings
{
    public class SystemSettingRepository
    {
        const string UpsertSql = @"MERGE INTO [dbo].[BvSystemSettings] AS target  
    USING (SELECT @SystemName AS [SystemName]) AS source  
    ON (target.[SystemName] = source.[SystemName])
    WHEN MATCHED THEN
        UPDATE SET [Value] = @Value, [DisplayName] = @DisplayName, [Group] = @Group, [Description] = @Description, [Type] = @Type, [Hidden] = @Hidden
    WHEN NOT MATCHED THEN
        INSERT ([SystemName], [Value], [DisplayName], [Group], [Description], [Type], [Hidden])
        VALUES (@SystemName, @Value, @DisplayName, @Group, @Description, @Type, @Hidden);";
        
        public IEnumerable<SystemSetting> GetSystemSettingsForCompany(int companyId)
        {
            return GetSettingsFromDatabase(companyId == 0
                ? DbLib.GetCatiDefaultConnectInfo().GetConnectString()
                : DbLib.GetCatiConnectInfo(companyId).GetConnectString());
        }

        public void SetVersion(AppType appType, string value)
        {
            var settingName = GetSettingName(appType);
            var connectionString = DbLib.GetCatiDefaultConnectInfo().GetConnectString();
            var setting = GetSingleSettingFromDatabase(connectionString, settingName);
            if (setting == null) 
            {
                throw new Exception($"Unknown version setting: {settingName}");
            }

            setting.Value = value;
            Upsert(setting, connectionString);
        }

        private string GetSettingName(AppType appType)
        {
            switch (appType)
            {
                case AppType.CatiInterviewerApi:
                    return "Setup.InterviewerAPIVersion";
                case AppType.CatiInterviewerClient:
                    return "Setup.BBCCVersion";
                case AppType.CatiBackend:
                    return "Setup.BackendVersion";
                case AppType.InterviewerConsoleVersion:
                    return "Setup.InterviewerConsoleVersion";
                case AppType.MonitoringConsoleVersion:
                    return "Setup.MonitoringConsoleVersion";
                default:
                    throw new Exception($"Not supported application type: {appType}");
            }
        }

        public void SetSystemSettingsForCompany(string name, string value, int companyId)
        {
            var defaultSetting = GetDefaultSetting(name);
            if (defaultSetting == null)
            {
                throw new ArgumentException($"No such setting {name}", nameof(name));
            }

            var connectionString = DbLib.GetCatiConnectInfo(companyId).GetConnectString();
            defaultSetting.Value = value;
            Upsert(defaultSetting, connectionString);
        }

        private void Upsert(SystemSetting entity, string connectionString)
        {
            var parameters = GetSqlParams(entity);

            using var connection = new SqlConnection(connectionString);
            connection.Execute(UpsertSql, parameters);
        }

        public SystemSetting GetSingleSettingForCompany(string name, int companyId)
        {
            if (companyId <= 0) throw new ArgumentOutOfRangeException(nameof(companyId));

            return GetSingleSettingFromDatabase(DbLib.GetCatiConnectInfo(companyId).GetConnectString(), name);
        }

        public SystemSetting GetDefaultSetting(string name)
        {
            return GetSingleSettingFromDatabase(DbLib.GetCatiDefaultConnectInfo().GetConnectString(), name);
        }

        public IEnumerable<SystemSetting> GetDefaultSystemSettings()
        {
            return GetSettingsFromDatabase(DbLib.GetCatiDefaultConnectInfo().GetConnectString());
        }

        private IEnumerable<SystemSetting> GetSettingsFromDatabase(string connectionString)
        {
            const string query = "SELECT [SystemName], [DisplayName], [Group], [Description], [Type], [Hidden], [Value] FROM dbo.[BvSystemSettings]";

            using (var connection = new SqlConnection(connectionString))
            {
                return connection.Query<SystemSetting>(query);
            }
        }

        private SystemSetting GetSingleSettingFromDatabase(string connectionString, string name)
        {
            const string query = "SELECT [SystemName], [DisplayName], [Group], [Description], [Type], [Hidden], [Value] FROM dbo.[BvSystemSettings] WHERE SystemName = @SystemName";

            using (var connection = new SqlConnection(connectionString))
            {
                return connection.QuerySingleOrDefault<SystemSetting>(query, new { SystemName = name });
            }
        }

        private object GetSqlParams(SystemSetting entity)
        {
            return new
            {
                entity.SystemName,
                entity.DisplayName,
                entity.Group,
                entity.Description,
                entity.Type,
                entity.Hidden,
                entity.Value
            };
        }
    }
}
