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
    public class FormQuestionListAddon : AddonBaseClass {
        //
        public const string guidPortalFeature = "{540D0034-E405-4EC9-B80D-038056053923}";
        public const string guidAddon = "{1373B564-3722-478E-B693-E007B2547B3F}";
        public const string viewName = "formQuestionList";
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
        public static bool processView(ApplicationModel app, RequestModel request, ref string userErrorMessage) {
            CPBaseClass cp = app.cp;
            try {
                // 
                // -- validate portal environment
                if (!cp.AdminUI.EndpointContainsPortal()) {
                    RedirectController.redirectToFormQuestionList(cp, request.formId, request.formPageId);
                    return false;
                }
                // 
                // -- cancel button
                if (request.button.Equals(Constants.buttonCancel)) {
                    RedirectController.redirectToFormPageEdit(cp, request.formId, request.formPageId);
                    return false;
                }
                //
                // -- form required
                if (request.formId <= 0) {
                    RedirectController.redirectToFormList(cp);
                    return false;
                }
                //
                // -- form page required
                if (request.formPageId <= 0) {
                    RedirectController.redirectToFormPageList(cp, request.formId);
                    return false;
                }
                //
                // -- add button
                if (request.button.Equals(Constants.ButtonAdd)) {
                    RedirectController.redirectToFormQuestionAdd(cp, request.formId, request.formPageId);
                    return false;
                }
                return true;
            } catch (Exception ex) {
                cp.Site.ErrorReport(ex);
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
                FormPageModel formPage = DbBaseModel.create<FormPageModel>(cp, request.formPageId);
                if (formPage == null) {
                    RedirectController.redirectToFormPageList(cp, request.formId);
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
                    name = "questionName",
                    caption = "Question Name",
                    captionClass = AfwStyles.afwTextAlignLeft,
                    cellClass = AfwStyles.afwTextAlignLeft,
                    sortable = true,
                    downloadable = true
                });
                layoutBuilder.addColumn(new ReportListColumnBaseClass {
                    name = "questionCaption",
                    caption = "Question",
                    captionClass = AfwStyles.afwTextAlignLeft,
                    cellClass = AfwStyles.afwTextAlignLeft,
                    sortable = true,
                    downloadable = true
                });
                layoutBuilder.addColumn(new ReportListColumnBaseClass {
                    name = "inputTypeId",
                    caption = "Type",
                    captionClass = AfwStyles.afwTextAlignLeft,
                    cellClass = AfwStyles.afwTextAlignLeft,
                    sortable = true,
                    downloadable = true
                });
                layoutBuilder.addColumn(new ReportListColumnBaseClass {
                    name = "required",
                    caption = "Required",
                    captionClass = AfwStyles.afwTextAlignLeft,
                    cellClass = AfwStyles.afwTextAlignLeft,
                    sortable = true,
                    downloadable = true
                });
                layoutBuilder.addColumn(new ReportListColumnBaseClass {
                    name = "formPageName",
                    caption = "Form Page",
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
                    "questionName" => "q.name",
                    "questionCaption" => "q.caption",
                    "inputTypeId" => "q.inputTypeId",
                    "required" => "q.required",
                    "formPageName" => "p.name",
                    "sortOrder" => "q.sortOrder",
                    _ => "q.sortOrder"
                };
                string sortDirection = (layoutBuilder.sortDirection == "desc") ? "desc" : "asc";
                string orderBy = (string.IsNullOrEmpty(layoutBuilder.sortField)) ? "f.id,p.sortOrder,p.id,q.sortorder,q.id" : $"{sqlSortField} {sortDirection}";
                //
                // -- get data
                FormQuestionListDataModel data = new(cp, request, orderBy, layoutBuilder.sqlSearchTerm, layoutBuilder.paginationPageNumber, layoutBuilder.paginationPageSize);
                //
                layoutBuilder.recordCount = data.rowCount;
                //
                int rowPtr = 0;
                int rowPtrStart = layoutBuilder.paginationPageSize * (layoutBuilder.paginationPageNumber - 1);
                int formQuestionsCid = cp.Content.GetID("Form Questions");
                foreach (var row in data.rowData) {
                    layoutBuilder.addRow();
                    //
                    layoutBuilder.setCell((rowPtrStart + rowPtr + 1).ToString());
                    //
                    layoutBuilder.setCellHtml($"<input type=checkbox name=\"row{rowPtr}\" value=\"{row.formPageId}\">");
                    //
                    // -- question name
                    string formQuestionEditLink = cp.AdminUI.GetPortalFeatureLink(Constants.guidPortalForms, FormQuestionEditAddon.guidPortalFeature) + $"&{Constants.rnFormId}={row.formId}&{Constants.rnFormPageId}={row.formPageId}&{Constants.rnFormQuestionId}={row.formQuestionId}";
                    layoutBuilder.setCellHtml($"<a href=\"{formQuestionEditLink}\">{cp.Utils.EncodeHTML(row.formQuestionName)}</a>", row.formQuestionName);
                    //
                    // -- question (caption)
                    layoutBuilder.setCell(row.formQuestionCaption);
                    //
                    // -- type
                    layoutBuilder.setCell(FormQuestionModel.getInputTypeName(row.formQuestionInputTypeId));
                    //
                    // -- required
                    layoutBuilder.setCell(row.formQuestionRequired ? "Yes" : "No");
                    //
                    // -- form page
                    string formPageEditLink = cp.AdminUI.GetPortalFeatureLink(Constants.guidPortalForms, FormQuestionEditAddon.guidPortalFeature) + $"&{Constants.rnFormId}={row.formId}&{Constants.rnFormPageId}={row.formPageId}";
                    layoutBuilder.setCellHtml($"<a href=\"{formPageEditLink}\">{cp.Utils.EncodeHTML(row.formPageName)}</a>", row.formPageName);
                    //
                    // -- sort order
                    layoutBuilder.setCell(row.formQuestionSortOrder);
                    //
                    // -- ellipsis menu
                    layoutBuilder.addRowEllipseMenuItem("Edit", $"?af=4&cid={formQuestionsCid}&id={row.formQuestionId}");
                    //
                    rowPtr += 1;
                }
                //
                // -- build page
                layoutBuilder.title = "Form Questions";
                layoutBuilder.description = "Forms are created by dropping the Form Widget on a page or by creating a form here, and adding Form-Pages, and Form-Questions to the form. Each time a user submits the form online it creates a Form Response.";
                layoutBuilder.paginationRecordAlias = "questions";
                layoutBuilder.portalSubNavTitleList.Add($"form: '{form.name}'");
                layoutBuilder.portalSubNavTitleList.Add((formPage == null ? "New Page" : $"page: {formPage.name}"));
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
                cp.Doc.AddRefreshQueryString(Constants.rnFormPageId, request.formPageId);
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
                formPageId = cp.Doc.GetInteger(Constants.rnFormPageId);
            }
            //
            public string button { get; }
            //
            public int formId { get; set; }
            //
            public int formPageId { get; set; }
        }
    }
}