using System;
using System.Collections.Generic;
using System.Text;
using Sage.CRM.WebObject;

namespace Wealth_Management
{
    public class ClientOnBoardPage : Web
    {
        public override void BuildContents()
        {
            // Load Tabs
            GetTabs();

            // Page Title
            AddContent("<h2>Client On-boarding Module</h2>");
            AddContent("<p><strong>Status:</strong> Initial Placeholder Page - Under Development</p>");
            AddContent("<BR>");

            // Placeholder Information for Client (Explaining Planned Features)
            AddContent("<h3>Planned Features for Client On-boarding:</h3>");
            AddContent("<ul>");
            AddContent("<li><strong>Proposal Generation:</strong> Generate investment proposals for clients based on their risk profiles and investment preferences from the Investment Module.</li>");//Maybe add a button which takes you to a page where you can insert this information in
            AddContent("<li><strong>Digital Contracts:</strong> Allow clients to sign contracts digitally, and store these documents securely within the system.</li>");//Add a button which brings up a wizard or maybe takes you to the web portal to create the client
            AddContent("</ul>");

            AddContent("<BR>");
            AddContent("<p><strong>Future Options:</strong> Self-service onboarding, integrated document uploads, compliance checks.</p>");
            AddContent("<BR>");


            // Example showing system parameter values (for future reference)
            AddContent("<p>The time as you logged into this tab was: " +DateTime.Now.ToString() + "</p>");

            AddContent("<BR>");

           //Can add buttons later to take you to a page where a user could be create or added to the client list
          //Maybe if sage allows it i can add a wizard for the on boarding process
        }
    }
}
