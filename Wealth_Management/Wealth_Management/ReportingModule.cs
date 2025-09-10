using System;
using System.Collections.Generic;
using System.Text;
using Sage.CRM.WebObject;
using Sage.CRM.Wrapper;

namespace Wealth_Management
{
    public class ReportingPage : Web
    {
        public override void BuildContents()
        {
            // Load Tabs
            GetTabs();

            // Page Title
            AddContent("<h2>Reporting Module</h2>");
            AddContent("<p><strong>Status:</strong> Initial Placeholder Page - Under Development</p>");
            AddContent("<BR>");

            // Placeholder Information for Client (Explaining Planned Features)
            AddContent("<h3>Planned Features for Reporting Module:</h3>");
            AddContent("<ul>");
            AddContent("<li><strong>Self-Service Portal Reports:</strong> Clients and advisers will be able to generate reports through the online portal, including investment summaries, risk reports, and transaction history.</li>");
            AddContent("<li><strong>Adviser Dashboard:</strong> Advisers will have a personalized dashboard to track client activities, pending actions, and portfolio performance.</li>");
            AddContent("<li><strong>Mobile App Integration:</strong> Key reports and summaries will be accessible via the mobile app for easy on-the-go access.</li>");
            AddContent("</ul>");


            AddContent("<p><strong>Future Options:</strong> Automated report scheduling, email distribution of reports, and client-specific report customization.</p>");
            AddContent("<BR>");

            AddUrlButton("Web Portal", "", "http://localhost/newPractice/");

        }
    }
}
