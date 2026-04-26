using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppClientAnnualReport
{
    public int ClientAnnualReportId { get; set; }

    public int ClientId { get; set; }

    public string ReportYear { get; set; } = null!;

    public bool? ReportHaziShnati126 { get; set; }

    public bool? ReportSofShana126 { get; set; }

    public bool? ItkabelHazara126 { get; set; }

    public bool? NishlachChatum126 { get; set; }

    public DateOnly? HatamotBankTo { get; set; }

    public DateOnly? HatamotSpakimTo { get; set; }

    public bool? ReportCaspi { get; set; }

    public bool? Protocols { get; set; }

    public bool? AsifaShnatit { get; set; }

    public bool? ReportMiluli { get; set; }

    public bool? DocReturnSign { get; set; }

    public bool? SendToMasHachnasaSign { get; set; }

    public bool? SendToRashamSign { get; set; }

    public bool? PkudotNosafotTransferIncom { get; set; }

    public bool? IsSend101 { get; set; }

    public string? Comment { get; set; }

    public virtual AppClient Client { get; set; } = null!;
}
