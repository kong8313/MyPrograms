using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;

public class TransferOptions
{
    public string Resource;

    public ConsoleTransferType Type;

    public bool AllowInterviewing;
}