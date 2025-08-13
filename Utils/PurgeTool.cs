using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HESCOExporter.Utils
{
    #region Imported Namespaces
    using System;
    using System.Collections.Generic;
    using Autodesk.Revit.DB;
    using Autodesk.Revit.UI;
    #endregion

    public class PurgeTool
    {
        /// <summary>
        /// The GUID of the 'Project contains unused families and types' PerformanceAdviserRuleId.
        /// </summary>
        private const string PurgeGuid = "e8c63650-70b7-435a-9010-ec97660c1bda";

        /// <summary>
        /// Get all purgeable elements.
        /// Intended for Revit 2017+ as versions up to and including Revit 2016 throw an InternalException.
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="purgeableElementIds"></param>
        /// <returns>True if successful.</returns>
        public static bool GetPurgeableElements(Document doc, out ICollection<ElementId> purgeableElementIds)
        {
            purgeableElementIds = new List<ElementId>();

            try
            {
                // Create a new list of rules.
                IList<PerformanceAdviserRuleId> ruleIds = new List<PerformanceAdviserRuleId>();
                PerformanceAdviserRuleId ruleId = null;

                // Find the intended rule.
                if (GetPerformanceAdvisorRuleId(PurgeGuid, out ruleId))
                {
                    // Add the rule to the new list.
                    ruleIds.Add(ruleId);
                }
                else
                {
                    // Cannot find rule.
                    return false;
                }

                // Execute our chosen rule only.
                IList<FailureMessage> failureMessages = PerformanceAdviser.GetPerformanceAdviser().ExecuteRules(doc, ruleIds);

                if (failureMessages.Count > 0)
                {
                    // If there are any purgeable elements, we should have a failure message.
                    // The failure message should have a collection of failing elements - set to our out parameter.
                    purgeableElementIds = failureMessages[0].GetFailingElements();
                }

                // No errors - return true.
                return true;
            }
            catch (Autodesk.Revit.Exceptions.InternalException iex)
            {
                // This exception gets thrown a lot in earlier versions of Revit - up to and including Revit 2016.
                TaskDialog.Show("Error",iex.Message);
            }

            // Likely thrown an internal exception.
            return false;
        }

        /// <summary>
        /// Find a PerformanceAdviserRuleId with a GUID that matches a supplied GUID.
        /// </summary>
        /// <param name="guidStr"></param>
        /// <param name="ruleId"></param>
        /// <returns>True if successful, along with the rule as an out parameter.</returns>
        private static bool GetPerformanceAdvisorRuleId(string guidStr, out PerformanceAdviserRuleId ruleId)
        {
            ruleId = null;
            Guid guid = new Guid(guidStr);

            foreach (PerformanceAdviserRuleId rule in PerformanceAdviser.GetPerformanceAdviser().GetAllRuleIds())
            {
                // Check if the rule ID matches our rule GUID.
                if (rule.Guid.Equals(guid))
                {
                    // It does - set rule to our out parameter.
                    ruleId = rule;
                    return true;
                }
            }

            // Failed to find the rule matching our GUID.
            return false;
        }
    }

}
