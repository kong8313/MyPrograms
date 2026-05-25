using System;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.Databases;
using Confirmit.DataServices.RDataAccess;
using Confirmit.NetCore.Cati.Framework.Common;
using Microsoft.Data.SqlClient;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures;

public class SelectTaskChoiceCommandFixture : FixtureImp
{
    public async Task CheckManualSelectionValueInBvPersonAsync(int companyId, int personId, TaskChoiceMode expectedValue)
    {
        var retryNumber = 20;
        const int retryDelayMilliseconds = 500;
        
        using (var cn = SqlConnectionBuilder.GetSqlConnection(DbLib.GetCatiConnectInfo(companyId)))
        {
            await cn.OpenAsync();

            const string cmdText = "SELECT [ManualSelection] FROM [BvPerson] WHERE [SID] = @PersonSID";
            
            for (int attempt = 1; attempt <= retryNumber; attempt++)
            {
                using (var cmd = new SqlCommand(cmdText, cn))
                {
                    cmd.Parameters.AddWithValue("@PersonSID", personId);
                    var actualValue = await cmd.ExecuteScalarAsync();

                    if (actualValue != null && Convert.ToByte(expectedValue) == Convert.ToByte(actualValue))
                    {
                        return;
                    }

                    if (attempt < retryNumber)
                    {
                        await Task.Delay(retryDelayMilliseconds); 
                    }
                    else
                    {
                        Assert.Equal((byte)expectedValue, actualValue);
                    }
                }
            }
        }
    }
}