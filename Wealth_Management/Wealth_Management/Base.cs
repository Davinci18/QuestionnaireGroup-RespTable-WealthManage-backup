using System;
using System.Collections.Generic;
using System.Text;
using Sage.CRM.WebObject;



namespace Wealth_Management
{
    //static class AppFactory is REQUIRED!
    public static class AppFactory
    {

        public static void RunMyCustomPage(ref Web AretVal)
        {
            AretVal = new MyCustomPage();
        }

        public static void RunRiskPage(ref Web AretVal)
        {
            AretVal = new RiskPage();
        }

        public static void RunInvestmentPage(ref Web AretVal)
        {
            AretVal = new InvestmentPage();
        }

        public static void RunMarketingPage(ref Web AretVal)
        {
            AretVal = new MarketingPage();
        }

        public static void RunFinancialPage(ref Web AretVal)
        {
            AretVal = new FinancialPage();
        }

        public static void RunClientOnBoardPage(ref Web AretVal)
        {
            AretVal = new ClientOnBoardPage();
        }

        public static void RunMyReportingPage(ref Web AretVal)
        {
            AretVal = new ReportingPage();
        }

        public static void RunCommissionsPage(ref Web AretVal)
        {
            AretVal = new CommissionsPage();
        }

    }
}