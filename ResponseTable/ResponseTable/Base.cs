using System;
using System.Collections.Generic;
using System.Text;
using Sage.CRM.WebObject;

/* ********************************
 * Simple Sage CRM Application Extension 
 * 
 * Name: ResponseTable 
 * Created On: 5/19/2025 9:05:42 AM
 * Created By: Administrator
 * 
 *********************************/

namespace ResponseTable
{
    //static class AppFactory is REQUIRED!
    public static class AppFactory
    {

        public static void RunResponseDetails(ref Web AretVal)
        {
            AretVal = new ResponseDetails();
        }

        public static void RunResponseView(ref Web AretVal)
        {
            AretVal = new ResponseView();
        }

        public static void RunResponseNew(ref Web AretVal)
        {
            AretVal = new ResponseNew();
        }

        public static void RunResponseSummary(ref Web AretVal)
        {
            AretVal = new ResponseSummary(); 
        }

        public static void RunResponseChange(ref Web AretVal)
        {
            AretVal = new ResponseChange(); 
        }

        public static void RunResponseDelete(ref Web AretVal)
        {
            AretVal = new ResponseDelete();
        }

        public static void RunTesting(ref Web AretVal)
        {
            AretVal = new Testing();
        }
        
        public static void RunSummaryResponse(ref Web AretVal)
        {
            AretVal = new SummaryResponse();
        }

        public static void RunFullQuestionnaireEntry(ref Web AretVal)
        {
            AretVal = new FullQuestionnaireEntry();
        }

        public static void RunNewClient(ref Web AretVal)
        {
            AretVal = new NewClient();
        }
        
        public static void RunRiskAnswers(ref Web AretVal)
        {
            AretVal = new RiskAnswers();
        }
    }
}