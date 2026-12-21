using Contensive.FormWidget.Controllers;
using Contensive.FormWidget.Models.Db;
using Contensive.FormWidget.Models.Domain;
using Contensive.BaseClasses;
using Contensive.Models.Db;
using System;

namespace Contensive.FormWidget.Addons {
    //
    // ========================================================================================
    /// <summary>
    /// Meetings
    /// </summary>
    /// <remarks></remarks>
    public class FormPageEditAddon : AddonBaseClass {
        //
        public const string guidPortalFeature = "{0358AA13-2C29-4F82-B2DF-78D89E7DAE6A}";
        public const string guidAddon = "{4C25B351-C03B-4235-B3CA-094CDDC70430}";
        // 
        // =====================================================================================
        /// <summary>
        /// Addon interface
        /// </summary>
        /// <param name="cp"></param>
        /// <returns></returns>
        public override object Execute(CPBaseClass cp) {
            try {
                // 
                // -- authenticate/authorize
                if (!cp.User.IsAdmin) { return SecurityController.getNotAuthorizedHtmlResponse(cp); }
                //
                using (var app = new ApplicationModel(cp)) {
                    var request = new RequestModel(cp);
                    string userErrorMessage = "";
                    if (!processView(app, request, ref userErrorMessage)) { return ""; }
                    return getView(app, request, userErrorMessage);
                }
            } catch (Exception ex) {
                cp.Site.ErrorReport(ex);
                throw;
            }
        }
        // 
        // ====================================================================================================
        /// <summary>
        /// Process the view
        /// </summary>
        /// <param name="app"></param>
        /// <param name="cp"></param>
        /// <param name="request"></param>
        /// <param name="errorMessage"></param>
        public static bool processView(ApplicationModel app, RequestModel request, ref string errorMessage) {
            CPBaseClass cp = app.cp;
            try {
                // 
                // -- validate portal environment
                if (!cp.AdminUI.EndpointContainsPortal()) {
                    RedirectController.redirectToFormPageEdit(cp, request.formId, request.formPageId);
                    return false;
                }
                //
                // -- cancel button
                if (request.button.Equals(Constants.buttonCancel)) {
                    RedirectController.redirectToFormPageList(cp, request.formId);
                    return false;
                }
                //
                // -- form widget required, else redirect to form widget list
                if (request.formId <= 0) {
                    RedirectController.redirectToFormPageList(cp, request.formId);
                    return false;
                }
                //
                // -- save button
                if (request.button.Equals(Constants.buttonSave)) {
                    saveFormPage(cp, request);
                    return true;
                }
                //
                // -- ok button
                if (request.button.Equals(Constants.buttonOK)) {
                    saveFormPage(cp, request);
                    RedirectController.redirectToFormPageList(cp, request.formId);
                    return false;
                }
                // -- delete button
                if (request.button.Equals(Constants.buttonDelete)) {
                    foreach (var formQuestion in DbBaseModel.createList<FormQuestionModel>(cp, $"formid={request.formPageId}")) {
                        DbBaseModel.delete<FormQuestionModel>(cp, formQuestion.id);
                    }
                    DbBaseModel.delete<FormPageModel>(cp, request.formPageId);
                    RedirectController.redirectToFormPageList(cp, request.formId);
                    return false;
                }
                return true;
            } catch (Exception ex) {
                cp.Site.ErrorReport(ex);
                throw;
            }
        }
        // 
        // =====================================================================================
        //
        public static string getView(ApplicationModel app, RequestModel request, string userErrorMessage) {
            CPBaseClass cp = app.cp;
            try {
                //
                // -- init builder
                var layoutBuilder = cp.AdminUI.CreateLayoutBuilderNameValue();
                //
                // -- init parent portal data
                FormModel form = DbBaseModel.create<FormModel>(cp, request.formId);
                if (form == null) {
                    RedirectController.redirectToFormList(cp);
                    return "";
                }
                FormPageModel formPage = DbBaseModel.create<FormPageModel>(cp, request.formPageId);
                // 
                // -- add rows
                layoutBuilder.addRow();
                layoutBuilder.rowName = "Name";
                layoutBuilder.rowValue = cp.Html5.InputText(Constants.rnName, 255, formPage?.name ?? "", "form-control");
                layoutBuilder.rowHelp = "The name for this form page used by administrators to manage the form. The user will not see this name.";
                //
                layoutBuilder.addRow();
                layoutBuilder.rowName = "Description";
                layoutBuilder.rowValue = cp.Html5.InputHtml("description", 300, formPage?.description ?? "");
                layoutBuilder.rowHelp = "Enter optional form instructions. These instructions appear at the top of this page.";
                //
                // -- setup layout
                layoutBuilder.title = (formPage == null) ? "Add Form Page" : "Form Page";
                layoutBuilder.portalSubNavTitleList.Add($"form: '{form.name}'");
                layoutBuilder.portalSubNavTitleList.Add((formPage == null ? "New Page" : $"page: {formPage.name}"));
                layoutBuilder.description = "A form page is one page of questions a user see when submitting a form online. A form can have one or more form pages. Each form page contains one or more form questions.";
                layoutBuilder.callbackAddonGuid = guidAddon;
                layoutBuilder.failMessage = userErrorMessage;
                // 
                // -- add buttons
                layoutBuilder.addFormButton(Constants.buttonOK);
                layoutBuilder.addFormButton(Constants.buttonSave);
                layoutBuilder.addFormButton(Constants.buttonCancel);
                layoutBuilder.addFormButton(Constants.buttonDelete);
                // 
                //
                // -- set rqs for subnav links
                cp.Doc.AddRefreshQueryString(Constants.rnFormId, request.formId);
                cp.Doc.AddRefreshQueryString(Constants.rnFormPageId, request.formPageId);
                //
                return layoutBuilder.getHtml();
            } catch (Exception ex) {
                cp.Site.ErrorReport(ex);
                throw;
            }
        }
        // 
        // ====================================================================================================
        // 
        private static void saveFormPage(CPBaseClass cp, RequestModel request) {
            try {
                var formPage = DbBaseModel.create<FormPageModel>(cp, request.formPageId);
                if (formPage is null) {
                    formPage = DbBaseModel.addDefault<FormPageModel>(cp);
                    //
                    // -- important. this record becomes the current focus for the get method
                    request.formPageId = formPage.id;
                }
                formPage.name = request.name;
                formPage.description = request.description;
                formPage.formid = request.formId;
                formPage.save(cp);
            } catch (Exception ex) {
                cp.Site.ErrorReport(ex);
            }
        }
        // 
        // ====================================================================================================
        //
        public class RequestModel {
            //
            public RequestModel(CPBaseClass cp) {
                this.cp = cp;
                //
                // -- implement the remove-filter feature
                string removeFilter = cp.Doc.GetTextUnsafe(Constants.rnRemoveFilter);
                if (!string.IsNullOrEmpty(removeFilter)) { cp.Doc.SetProperty(removeFilter, ""); }
                //
                // -- initialize properties (cannot use default constructor)
                button = cp.Doc.GetTextUnsafe(Constants.rnButton);
                formId = cp.Doc.GetInteger(Constants.rnFormId);
                formPageId = cp.Doc.GetInteger(Constants.rnFormPageId);
                //
                // -- individual fields for the record, request name and requestModel name match the field name (except id)
                name = cp.Doc.GetTextSafe("name");
                description = cp.Doc.GetTextUnsafe("description");
            }
            private CPBaseClass cp;
            //
            public string button { get; }
            //
            public int formId { get; set; }
            //
            public int formPageId { get; set; }
            //
            public string name { get; set; }
            //
            public string description { get; set; }
        }
    }
}