using Contensive.FormWidget.Controllers;
using Contensive.FormWidget.Models.Db;
using Contensive.FormWidget.Models.Domain;
using Contensive.BaseClasses;
using Contensive.BaseClasses.LayoutBuilder;
using Contensive.Models.Db;
using System;
using static Contensive.BaseClasses.LayoutBuilder.LayoutBuilderBaseClass;

namespace Contensive.FormWidget.Addons {
    //
    // ========================================================================================
    /// <summary>
    /// Meetings
    /// </summary>
    /// <remarks></remarks>
    public class FormPageListAddon : AddonBaseClass {
        //
        public const string guidPortalFeature = "{66DD89C8-9AFB-43C7-9A67-4092E4F9819B}";
        public const string guidAddon = "{17319699-1BDB-420D-8B17-A21B04198321}";
        public const string viewName = "formPageList";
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
        // ========================================================================================
        // 
        public static bool processView(ApplicationModel app, RequestModel request, ref string errorMessage) {
            try {
                CPBaseClass cp = app.cp;
                // 
                // -- validate portal environment
                if (!cp.AdminUI.EndpointContainsPortal()) {
                    RedirectController.redirectToFormPageList(cp, request.formId);
                    return false;
                }
                //
                // -- form required
                if (request.formId <= 0) {
                    RedirectController.redirectToFormList(cp);
                    return false;
                }
                //
                // -- cancel button
                if (request.button.Equals(Constants.buttonCancel)) {
                    RedirectController.redirectToFormEdit(cp, request.formId);
                    return false;
                }
                //
                // -- add button
                if (request.button.Equals(Constants.ButtonAdd)) {
                    RedirectController.redirectToFormPageAdd(cp, request.formId);
                    return false;
                }
                return true;
            } catch (Exception ex) {
                app.cp.Site.ErrorReport(ex);
                throw;
            }
        }
        // 
        // ====================================================================================================
        /// <summary>
        /// Display a list of registrations -- REFACTOR. This is called from both the meetingList and the search.
        /// the registrationList view should call a getModel. That getModel can be shared with others.
        /// </summary>
        /// <param name="app"></param>
        /// <param name="request"></param>
        /// <param name="userErrorMessage"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        internal static string getView(ApplicationModel app, RequestModel request, string userErrorMessage) {
            CPBaseClass cp = app.cp;
            try {
                //
                // -- init layoutbuilder
                LayoutBuilderListBaseClass layoutBuilder = cp.AdminUI.CreateLayoutBuilderList(guidAddon);
                //
                // -- init parent portal data
                FormModel form = DbBaseModel.create<FormModel>(cp, request.formId);
                if (form == null) {
                    RedirectController.redirectToFormList(cp);
                    return "";
                }
                //
                // -- setup column headers
                layoutBuilder.addColumn(new ReportListColumnBaseClass {
                    caption = "",
                    captionClass = AfwStyles.afwWidth50px + AfwStyles.afwTextAlignCenter,
                    cellClass = AfwStyles.afwTextAlignCenter,
                    sortable = false,
                    downloadable = false
                });
                layoutBuilder.addColumn(new ReportListColumnBaseClass {
                    caption = "",
                    captionClass = AfwStyles.afwWidth50px + AfwStyles.afwTextAlignCenter,
                    cellClass = AfwStyles.afwTextAlignCenter,
                    sortable = false,
                    downloadable = false
                });
                layoutBuilder.addColumn(new ReportListColumnBaseClass {
                    name = "formPageName",
                    caption = "Form Page",
                    captionClass = AfwStyles.afwWidth400px + AfwStyles.afwTextAlignLeft,
                    cellClass = AfwStyles.afwTextAlignLeft,
                    sortable = true,
                    downloadable = true
                });
                layoutBuilder.addColumn(new ReportListColumnBaseClass {
                    name = "formName",
                    caption = "Form",
                    captionClass = AfwStyles.afwWidth400px + AfwStyles.afwTextAlignLeft,
                    cellClass = AfwStyles.afwTextAlignLeft,
                    sortable = true,
                    downloadable = true
                });
                layoutBuilder.addColumn(new ReportListColumnBaseClass {
                    name = "formQuestionCount",
                    caption = "Form Questions",
                    captionClass = AfwStyles.afwTextAlignLeft,
                    cellClass = AfwStyles.afwTextAlignLeft,
                    sortable = true,
                    downloadable = true
                });
                layoutBuilder.addColumn(new ReportListColumnBaseClass {
                    name = "sortOrder",
                    caption = "Sort Order",
                    captionClass = AfwStyles.afwTextAlignLeft,
                    cellClass = AfwStyles.afwWidth100px + AfwStyles.afwTextAlignLeft,
                    sortable = true,
                    downloadable = true
                });
                //
                // -- sort whitelist
                string sqlSortField = layoutBuilder.sortField switch {
                    "formPageName" => "p.name",
                    "formName" => "f.name",
                    "formQuestionCount" => "(select count(*) from ccFormQuestions where formid=p.id)",
                    "sortOrder" => "p.sortOrder",
                    _ => "p.sortorder"
                };
                string sortDirection = (layoutBuilder.sortDirection == "desc") ? "desc" : "asc";
                string orderBy = (string.IsNullOrEmpty(layoutBuilder.sortField)) ? "p.sortorder,p.id" : $"{sqlSortField} {sortDirection}";
                //
                // -- get data
                FormPageListDataModel data = new(cp, request, orderBy, layoutBuilder.sqlSearchTerm, layoutBuilder.paginationPageNumber, layoutBuilder.paginationPageSize);
                layoutBuilder.recordCount = data.rowCount;
                //
                int rowPtr = 0;
                int rowPtrStart = layoutBuilder.paginationPageSize * (layoutBuilder.paginationPageNumber - 1);
                int formPagesCid = cp.Content.GetID("Form Pages");
                foreach (var row in data.rowData) {
                    layoutBuilder.addRow();
                    //
                    layoutBuilder.setCell((rowPtrStart + rowPtr + 1).ToString());
                    //
                    layoutBuilder.setCellHtml($"<input type=checkbox name=\"row{rowPtr}\" value=\"{row.formPageId}\">");
                    //
                    // -- form page
                    string formPageEditLink = cp.AdminUI.GetPortalFeatureLink(Constants.guidPortalForms, FormPageEditAddon.guidPortalFeature) + $"&{Constants.rnFormId}={row.formId}&{Constants.rnFormPageId}={row.formPageId}";
                    layoutBuilder.setCellHtml($"<a href=\"{formPageEditLink}\">{cp.Utils.EncodeHTML(row.formPageName)}</a>", row.formPageName);
                    //
                    // -- form
                    string formLink = cp.AdminUI.GetPortalFeatureLink(Constants.guidPortalForms, FormEditAddon.guidPortalFeature) + $"&{Constants.rnFormId}={row.formId}";
                    layoutBuilder.setCellHtml($"<a href=\"{formLink}\">{cp.Utils.EncodeHTML(row.formName)}</a>", row.formName);
                    //
                    // -- form question count
                    string formQuestionListLink = cp.AdminUI.GetPortalFeatureLink(Constants.guidPortalForms, FormQuestionListAddon.guidPortalFeature) + $"&{Constants.rnFormId}={row.formId}&{Constants.rnFormPageId}={row.formPageId}";
                    layoutBuilder.setCellHtml($"<a href=\"{formQuestionListLink}\">{row.formQuestionCount}</a>", row.formQuestionCount.ToString());
                    //
                    // -- form page sort order
                    layoutBuilder.setCell(row.formPageSortOrder);
                    //
                    // -- ellipsis menu
                    layoutBuilder.addRowEllipseMenuItem("Edit", $"?af=4&cid={formPagesCid}&id={row.formPageId}");
                    //
                    rowPtr += 1;
                }
                //
                // -- build page
                layoutBuilder.title = "Form Pages";
                layoutBuilder.description = @"
                    Forms are created by dropping the Form Widget on a page or by creating a form here, and adding Form-Pages, and Form-Questions to the form. 
                    Each time a user submits the form online it creates a Form Response.";
                layoutBuilder.paginationRecordAlias = "forms";
                layoutBuilder.portalSubNavTitleList.Add($"form: '{form.name}'");
                layoutBuilder.failMessage = userErrorMessage;
                layoutBuilder.allowDownloadButton = true;
                // 
                // -- add buttons
                layoutBuilder.addFormButton(Constants.ButtonAdd);
                layoutBuilder.addFormButton(Constants.ButtonRefresh);
                layoutBuilder.addFormButton(Constants.buttonCancel);
                // 
                // -- add hiddens
                layoutBuilder.addFormHidden("rowCnt", rowPtr);
                //
                // -- set rqs for subnav links
                cp.Doc.AddRefreshQueryString(Constants.rnFormId, request.formId);
                //
                return layoutBuilder.getHtml();
            } catch (Exception ex) {
                cp.Site.ErrorReport(ex);
                throw;
            }
        }
        public class RequestModel {
            //
            public RequestModel(CPBaseClass cp) {
                string removeFilter = cp.Doc.GetTextUnsafe(Constants.rnRemoveFilter);
                if (!string.IsNullOrEmpty(removeFilter)) { cp.Doc.SetProperty(removeFilter, ""); }
                //
                button = cp.Doc.GetTextUnsafe(Constants.rnButton);
                formId = cp.Doc.GetInteger(Constants.rnFormId);
                //filterNotConfirmed = cp.Doc.GetBoolean(Constants.rnFilterNotConfirmed);
                //filterCancelled = cp.Doc.GetBoolean(Constants.rnFilterCancelled);
                //filterFromDate = cp.Doc.GetDate(Constants.rnFilterFromDate);
            }
            //
            public string button { get; }
            //
            public int formId { get; set; }
        }
    }
}