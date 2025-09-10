using System;
using System.Collections.Generic;
using System.Text;
using Sage.CRM.WebObject;

namespace Wealth_Management
{
    public class CommissionsPage : Web
    {
        public override void BuildContents()
        {
            // Load Tabs
            GetTabs();

            // Page Title
            AddContent("<h2>Commissions Module</h2>");
            AddContent("<p><strong>Status:</strong> Initial Placeholder Page - Under Development</p>");
            AddContent("<BR>");

            // Placeholder Information for Client (Explaining Planned Features)
            AddContent("<h3>Planned Features for Commissions Module:</h3>");
            AddContent("<ul>");
            AddContent("<li><strong>Commission Tracking:</strong> Calculate and track commissions for providers and advisers based on predefined charge codes and commission structures.</li>");
            AddContent("<li><strong>Sage300 Accounting Integration:</strong> Automatically post commission transactions to Sage300 Accounting for streamlined financial reporting.</li>");
            AddContent("<li><strong>Commission Reports:</strong> Generate reports showing historical commissions, outstanding payments, and upcoming scheduled payments.</li>");
            AddContent("<li><strong>Commission Reports:</strong>Maybe even add some graphs or a section where you put in an advisor's details in and it will show their comissions in a graph or report format.</li>");
            AddContent("</ul>");

            AddContent("<p><strong>Future Options:</strong> Adviser portal access for commission statements, automated payment reminders, and customizable commission rules per provider.</p>");
            AddContent("<BR>");

        }
    }
}
