using System;
using System.Collections.Generic;
using System.Text;
using Sage.CRM.WebObject;



namespace QuestionnaireGroup
{

    public static class AppFactory
    {

        public static void RunQuestionnaireGroupListPage(ref Web AretVal)
        {
            AretVal = new QuestionnaireGroupListPage();
        }

        public static void RunSummaryPage(ref Web AretVal)
        {
            AretVal = new SummaryPage();
        }


        public static void RunCustomQuestionsPage(ref Web AretVal)
        {
            AretVal = new CustomQuestions();
        }

        public static void RunNewQuestionnaireGroup(ref Web AretVal)
        {
            AretVal = new NewQuestionnaireGroup();
        }

        public static void RunQuesGroupChange(ref Web AretVal)
        {
            AretVal = new QuesGroupChange();
        }

        public static void RunQuesGroupDelete(ref Web AretVal)
        {
            AretVal = new QuesGroupDelete();
        }

        public static void RunAnswerRiskQuestionnaire(ref Web AretVal)
        {
            AretVal = new QuesGroupMasterAnswerPage();
        }

        public static void RunClientAna(ref Web AretVal)
        {
            AretVal = new ClientAna();
        }

        public static void RunCreateNewQuesMaster(ref Web AretVal)
        {
            AretVal = new CreateNewQuesMaster();
        }

        public static void RunTesting(ref Web AretVal)
        {
            AretVal = new Testing();
        }


    }
}