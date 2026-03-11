<%@ Page Language="C#" Inherits="System.Web.Mvc.ViewPage<dynamic>" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<!DOCTYPE html>

<html>
<head runat="server">
    <meta name="viewport" content="width=device-width" />
    <title>StockReportViwerPage</title>
    <script runat="server">
        void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                List<Bar.StockView> stock = null;
                using (Bar.medistoredbEntities dc = new Bar.medistoredbEntities())
                {
                    stock = dc.StockViews.OrderBy(a => a.item_no).ToList();
                    ReportViewer1.LocalReport.ReportPath = Server.MapPath("~/Report/StockReport.rdlc");
                    //ReportViewer1.LocalReport.ReportEmbeddedResource = Server.MapPath("~/Reports/StockReport.rdlc");
                    ReportViewer1.LocalReport.DataSources.Clear();
                    ReportDataSource rdc = new ReportDataSource("StockDataSet", stock);
                    ReportViewer1.LocalReport.DataSources.Add(rdc);
                    ReportViewer1.LocalReport.Refresh();
                }
            }
        }
    </script></head>
<body>
    <div>
        <form runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <rsweb:ReportViewer ID="ReportViewer1" runat="server" AsyncRendering="false" SizeToReportContent="true" Height="800px" Width="800px" ShowRefreshButton="True" ShowPrintButton="True">
            <%--<LocalReport ReportPath="Your report path here"></LocalReport>--%>
        </rsweb:ReportViewer>
            </form>
    </div>
</body>
</html>
