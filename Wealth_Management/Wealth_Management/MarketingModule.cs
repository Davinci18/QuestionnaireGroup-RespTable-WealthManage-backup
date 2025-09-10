using System;
using System.Collections.Generic;
using System.Text;
using Sage.CRM.WebObject;

namespace Wealth_Management
{
    public class MarketingPage : Web
    {
        public override void BuildContents()
        {
            // Load Tabs
            GetTabs();

            // Page Title
            AddContent("<h2>Marketing Module</h2>");
            AddContent("<p><strong>Status:</strong> Initial Placeholder Page - Under Development</p>");
            AddContent("<BR>");

            // Placeholder Information for Client (Explaining Planned Features)
            AddContent("<h3>Planned Features for Marketing Module:</h3>");
            AddContent("<ul>");
            AddContent("<li><strong>Email Campaign Management:</strong> Create and manage email campaigns targeted at specific client segments or based on client risk/investment profiles.</li>");
            AddContent("<li><strong>Client Communication Tracking:</strong> Track client interactions and responses to marketing campaigns for better follow-up actions.</li>");
            AddContent("<li><strong>Integration with CRM Contacts:</strong> Seamless connection with client and adviser contact information stored in CRM for efficient campaign delivery.</li>");
            AddContent("<li><strong>Button which links to email or other communications options:</strong> Add a button or 2 to give the advisor the option to communicate something to a client/ company or many collegues.</li>");
            AddContent("</ul>");


            AddContent("<p><strong>Future Options:</strong> Social media integration, automated follow-up campaigns, SMS marketing tools, and advanced analytics for campaign performance.</p>");
            AddContent("<BR>");

        }
    }
}
