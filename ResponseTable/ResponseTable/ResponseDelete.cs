using System.Collections.Generic;
using System.Text;
using Sage.CRM.WebObject;
using Sage.CRM.Blocks;
using Sage.CRM.Controls;
using Sage.CRM.Data;
using Sage.CRM.HTML;
using Sage.CRM.Utils;
using Sage.CRM.Graphics;
using System;

namespace ResponseTable
{
    public class ResponseDelete : Web
    {
        public override void BuildContents()
        {
            string id = GetContextInfo("ResponseTable", "Resp_ResponseTableID");

            if (!string.IsNullOrEmpty(id))
            {
                Record product = FindCurrentRecord("ResponseTable");

                if (product != null)
                {
                    product.DeleteRecord = true;
                    product.SaveChanges();
                }

            }

            Dispatch.Redirect(UrlDotNet("ResponseTable", "RunResponseView") +
                               "&Key0=4&Key4=" + GetContextInfo("User", "User_UserId") +
                               "&dotnetdll=ResponseTable&dotnetfunc=RunResponseView&J=ResponseTable&T=User");

        }



    }
}




