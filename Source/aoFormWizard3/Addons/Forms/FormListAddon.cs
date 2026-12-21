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
    public class FormListAddon : AddonBaseClass {
        //
        public const string guidPortalFeature = "{F043F3E1-1F5D-4D6E-A2D9-45124EE66D72}";
        public const string guidAddon = "{F2E3D417-8C2B-49FF-A568-57A04414A8A1}";
        public const string viewName = "FormList";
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
        /// <summary>
        /// return true to display this form, false to skip the form and return
        /// </summary>
        /// <param name="app"></param>
        /// <param name="request"></param>
        /// <param name="userErrorMessage"></param>
        /// <returns></returns>
        public static bool processView(ApplicationModel app, RequestModel request, ref string userErrorMessage) {
            CPBaseClass cp = app.cp;
            try {
                // 
                // -- validate portal environment
                if (!cp.AdminUI.EndpointContainsPortal()) {
                    RedirectController.redirectToFormList(cp);
                    return false;
                }
                // 
                // -- cancel button
                if (request.button.Equals(Constants.buttonCancel)) {
                    RedirectController.redirectToFormList(cp);
                    return false;
                }
                // 
                // -- add button
                if (request.button.Equals(Constants.ButtonAdd)) {
                    RedirectController.redirectToFormAdd(cp);   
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
                    name = "formName",
                    caption = "Form",
                    captionClass = AfwStyles.afwWidth400px + AfwStyles.afwTextAlignLeft,
                    cellClass = AfwStyles.afwTextAlignLeft,
                    sortable = true,
                    downloadable = true
                });
                layoutBuilder.addColumn(new ReportListColumnBaseClass {
                    name = "formResponseCount",
                    caption = "Responses",
                    captionClass = AfwStyles.afwTextAlignLeft,
                    cellClass = AfwStyles.afwTextAlignLeft,
                    sortable = true,
                    downloadable = true
                });
                //
                // -- sort whitelist
                string sqlSortField = layoutBuilder.sortField switch {
                    "formName" => "f.name",
                    "formResponseCount" => "(select count(*) from ccFormResponse r where r.formId=f.id)",
                    _ => "f.id"
                };
                string sortDirection = (layoutBuilder.sortDirection == "desc") ? "desc" : "asc";
                string orderBy = (string.IsNullOrEmpty(layoutBuilder.sortField)) ? "f.id desc" : $"{sqlSortField} {sortDirection}";
                //
                // -- build data
                FormListDataModel data = new(cp, request, orderBy, layoutBuilder.sqlSearchTerm, layoutBuilder.paginationPageNumber, layoutBuilder.paginationPageSize);
                //
                layoutBuilder.recordCount = data.rowCount;
                //
                int rowPtr = 0;
                int rowPtrStart = layoutBuilder.paginationPageSize * (layoutBuilder.paginationPageNumber - 1);
                int formsCid = cp.Content.GetID("forms");
                foreach (var row in data.rowData) {
                    layoutBuilder.addRow();
                    //
                    layoutBuilder.setCell((rowPtrStart + rowPtr + 1).ToString());
                    //
                    layoutBuilder.setCellHtml($"<input type=checkbox name=\"row{rowPtr}\" value=\"{row.formId}\">");
                    //
                    string formLink = cp.AdminUI.GetPortalFeatureLink(Constants.guidPortalForms, FormEditAddon.guidPortalFeature) + $"&{Constants.rnFormId}={row.formId}";
                    layoutBuilder.setCellHtml($"<a href=\"{formLink}\">{cp.Utils.EncodeHTML(string.IsNullOrEmpty(row.formName) ? "(Unnamed Form)" : row.formName)}</a>", row.formName);
                    //
                    string formResponseCountLink = cp.AdminUI.GetPortalFeatureLink(Constants.guidPortalForms, FormResponseListAddon.guidPortalFeature) + $"&{Constants.rnFormId}={row.formId}";
                    layoutBuilder.setCellHtml($"<a href=\"{formResponseCountLink}\">{row.formResponseCount}</a>", row.formResponseCount.ToString());
                    //
                    // -- ellipsis menu
                    layoutBuilder.addRowEllipseMenuItem("Edit", $"?af=4&cid={formsCid}&id={row.formId}");
                    //
                    rowPtr += 1;
                }
                //
                // -- setup layout
                layoutBuilder.title = "Form List";
                layoutBuilder.description = "Forms are created by dropping the Form Widget on a page or by creating a form here, and adding Form-Pages, and Form-Questions to the form. Each time a user submits the form online it creates a Form Response.";
                layoutBuilder.paginationRecordAlias = "forms";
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
                // -- feature subnav link querystring - clicks must include these values
                //cp.Doc.AddRefreshQueryString(Constants.rnMeetingId, meetingId);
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
                sampleId = cp.Doc.GetInteger(Constants.rnSampleId);
            }
            //
            public string button { get; }
            //
            public int sampleId { get; set; }
        }
    }
}