using System;
using System.Collections.Generic;
using System.Text;
using Sage.CRM.WebObject;

namespace Wealth_Management
{
    public class FinancialPage : Web
    {
        public override void BuildContents()
        {
            // Load Tabs
            GetTabs();

            // Page Title
            AddContent("<h2>Financial Planning Module</h2>");
            AddContent("<p><strong>Status:</strong> Initial Placeholder Page - Under Development</p>");
            AddContent("<BR>");

            // Placeholder Information for Client (Explaining Planned Features)
            AddContent("<h3>Planned Features for Financial Planning:</h3>");
            AddContent("<ul>");
            AddContent("<li><strong>Tax Planning Tools:</strong> Need to provide tools which help clients manage tax-efficient strategies and generate tax reports.</li>");
            AddContent("<li><strong>Wills and Estate Planning:</strong> Assist clients in creating or adjusting their wills and organizing their estate plans for maximum growth</li>");
            AddContent("<li><strong>Medical and Life Planning:</strong> We need to take into account for medical insurance, life coverage, and healthcare-related expenses.</li>");
            AddContent("<li><strong>Investment and Retirement Planning Tools:</strong> Offer calculators, projections, and guidance for long-term investments and retirement planning.</li>");
            AddContent("</ul>");



            AddContent("<p><strong>Future Options:</strong> Financial calculators, document templates, and integration with external financial planning services.</p>");
            AddContent("<BR>");

        }
    }
}
