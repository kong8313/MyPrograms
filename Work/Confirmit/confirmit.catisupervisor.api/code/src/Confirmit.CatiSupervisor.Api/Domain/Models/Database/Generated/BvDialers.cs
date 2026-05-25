using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvDialers
{
    public int Id { get; set; }

    public string Name { get; set; }

    public string ConnectionParameters { get; set; }

    public string ConfigurationParameters { get; set; }

    public int TenantId { get; set; }

    public bool DialerOperationalStateNotification { get; set; }

    public string WhiteList { get; set; }

    public byte DialTypeId { get; set; }

    public bool IsActive { get; set; }

    public byte[] LastSelected { get; set; }

    public int? DialerConfigurationTypeId { get; set; }

    public int? ReconnectionDuration { get; set; }

    public int ExpectedState { get; set; }

    public string DialerInterfaceVersion { get; set; }

    public string DialerDriver { get; set; }

    public string DialerDriverVersion { get; set; }

    public string Features { get; set; }

    public virtual ICollection<BvCallCenter> CallCenter { get; set; } = new List<BvCallCenter>();
}
