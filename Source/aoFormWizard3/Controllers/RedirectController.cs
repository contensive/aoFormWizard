using Contensive.FormWidget.Addons;
using Contensive.BaseClasses;
using System;

namespace Contensive.FormWidget.Controllers {
    public class RedirectController {
        //
        // -- Redirect to form overview dashboard
        //
        public static void redirectToFormPortal(CPBaseClass cp) {
            cp.AdminUI.RedirectToPortalFeature(Constants.guidPortalForms, "");
        }
        //
        // -- Form
        //
        public static void redirectToFormList(CPBaseClass cp) {
            cp.AdminUI.RedirectToPortalFeature(Constants.guidPortalForms, FormListAddon.guidPortalFeature);
        }
        //
        public static void redirectToFormAdd(CPBaseClass cp) {
            cp.AdminUI.RedirectToPortalFeature(Constants.guidPortalForms, FormEditAddon.guidPortalFeature);
        }
        //
        public static void redirectToFormEdit(CPBaseClass cp, int formId) {
            cp.AdminUI.RedirectToPortalFeature(Constants.guidPortalForms, FormEditAddon.guidPortalFeature, buildLinkAppend(cp, Constants.rnFormId, formId));
        }
        //
        // -- Form Emails
        //
        public static void redirectToFormEmailEdit(CPBaseClass cp, int formId) {
            cp.AdminUI.RedirectToPortalFeature(Constants.guidPortalForms, FormEmailEditAddon.guidPortalFeature, buildLinkAppend(cp, Constants.rnFormId, formId));
        }
        //
        // -- Form Buttons
        //
        public static void redirectToFormButtonEdit(CPBaseClass cp, int formId) {
            cp.AdminUI.RedirectToPortalFeature(Constants.guidPortalForms, FormButtonEditAddon.guidPortalFeature, buildLinkAppend(cp, Constants.rnFormId, formId));
        }
        //
        // -- Form Submit
        //
        public static void redirectToFormSubmitEdit(CPBaseClass cp, int formId) {
            cp.AdminUI.RedirectToPortalFeature(Constants.guidPortalForms, FormSubmitEditAddon.guidPortalFeature, buildLinkAppend(cp, Constants.rnFormId, formId));
        }
        //
        // -- Form Features
        //
        public static void redirectToFormFeatureEdit(CPBaseClass cp, int formId) {
            cp.AdminUI.RedirectToPortalFeature(Constants.guidPortalForms, FormFeatureEditAddon.guidPortalFeature, buildLinkAppend(cp, Constants.rnFormId, formId));
        }
        //
        // -- Form Page
        //
        public static void redirectToFormPageList(CPBaseClass cp, int formId) {
            cp.AdminUI.RedirectToPortalFeature(Constants.guidPortalForms, FormPageListAddon.guidPortalFeature, buildLinkAppend(cp, Constants.rnFormId, formId));
        }
        //
        public static void redirectToFormPageAdd(CPBaseClass cp, int formId) {
            cp.AdminUI.RedirectToPortalFeature(Constants.guidPortalForms, FormPageEditAddon.guidPortalFeature, buildLinkAppend(cp, Constants.rnFormId, formId));
        }
        //
        public static void redirectToFormPageEdit(CPBaseClass cp, int formId, int formPageId) {
            string linkAppend = buildLinkAppend(cp, Constants.rnFormId, formId)
                + buildLinkAppend(cp, Constants.rnFormPageId, formPageId);
            cp.AdminUI.RedirectToPortalFeature(Constants.guidPortalForms, FormPageEditAddon.guidPortalFeature, linkAppend);
        }
        //
        // -- Form Question
        //
        public static void redirectToFormQuestionList(CPBaseClass cp, int formId, int formPageId) {
            string linkAppend = buildLinkAppend(cp, Constants.rnFormId, formId)
                + buildLinkAppend(cp, Constants.rnFormPageId, formPageId);
            cp.AdminUI.RedirectToPortalFeature(Constants.guidPortalForms, FormQuestionListAddon.guidPortalFeature, linkAppend);
        }
        //
        public static void redirectToFormQuestionAdd(CPBaseClass cp, int formId, int formPageId) {
            string linkAppend = buildLinkAppend(cp, Constants.rnFormId, formId)
                + buildLinkAppend(cp, Constants.rnFormPageId, formPageId);
            cp.AdminUI.RedirectToPortalFeature(Constants.guidPortalForms, FormQuestionEditAddon.guidPortalFeature, linkAppend);
        }
        //
        public static void redirectToFormQuestionEdit(CPBaseClass cp, int formId, int formPageId, int formQuestionId) {
            string linkAppend = buildLinkAppend(cp, Constants.rnFormId, formId)
                + buildLinkAppend(cp, Constants.rnFormPageId, formPageId)
                + buildLinkAppend(cp, Constants.rnFormQuestionId, formQuestionId);
            cp.AdminUI.RedirectToPortalFeature(Constants.guidPortalForms, FormQuestionEditAddon.guidPortalFeature, linkAppend);
        }
        //
        // -- Form Response / Submission
        //
        public static void redirectToFormResponseList(CPBaseClass cp, int formId) {
            cp.AdminUI.RedirectToPortalFeature(Constants.guidPortalForms, FormResponseListAddon.guidPortalFeature, buildLinkAppend(cp, Constants.rnFormId, formId));
        }
        //
        public static void redirectToFormResponseDetail(CPBaseClass cp, int formId, int formResponseId) {
            string linkAppend = buildLinkAppend(cp, Constants.rnFormId, formId)
                + buildLinkAppend(cp, Constants.rnFormResponseId, formResponseId);
            cp.AdminUI.RedirectToPortalFeature(Constants.guidPortalForms, FormResponseDetailsAddon.guidPortalFeature, linkAppend);
        }
        //
        // ====================================================================================================
        /// <summary>
        /// Build a linkAppend fragment for a key/value pair, but only if the value is not already
        /// on the original request querystring. RedirectToPortalFeature appends getOriginalQueryString()
        /// which carries forward all original querystring values, so passing them in linkAppend too
        /// would cause duplication (e.g., formId=1,1).
        /// </summary>
        private static string buildLinkAppend(CPBaseClass cp, string key, int value) {
            var qs = cp.Request.QueryStringDictionary;
            if (qs != null && qs.TryGetValue(key, out string existingValue)) {
                if (existingValue == value.ToString()) {
                    return "";
                }
            }
            return $"&{key}={value}";
        }
    }
}