import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SharedModule } from '../_shared/shared.module';
import { RouterModule, Routes } from '@angular/router';

import { SearchClientComponent } from './search-client/search-client.component';
import { ExportFeesDialogComponent } from './search-client/export-fees-dialog/export-fees-dialog.component';


import { PagesComponent } from './pages.component';

import { ClientTabsComponent } from './client/client-tabs.component';
import { ClientDetailsComponent } from './client/client-details/client-details.component';
import { MAT_DATE_LOCALE, MAT_RIPPLE_GLOBAL_OPTIONS } from '@angular/material/core';

import { FormlyFieldConfig, FormlyModule } from '@ngx-formly/core';
import { FormlyMaterialModule } from '@ngx-formly/material';
import { FormlyMatDatepickerModule } from '@ngx-formly/material/datepicker';
import { FormlyMatToggleModule } from '@ngx-formly/material/toggle';

import { MAT_FORM_FIELD_DEFAULT_OPTIONS, MatFormFieldModule } from '@angular/material/form-field';
import { BankDetailsComponent } from './client/bank-details/bank-details.component';
import { DialogFormComponent } from './_shared/dialog-form/dialog-form.component';
import { ClientContactComponent } from './client/client-contact/client-contact.component';
import { ClientEmployeeComponent } from './client/client-mikdamot-employee/client-mikdamot-employee.component';
import { AuthGuard } from '../_core/helpers';
import { ClientMonthlyReportComponent } from './client-monthly-report/client-monthly-report.component';
import { ClientAnnualReportComponent } from './client-annual-report/client-annual-report.component';
import { ClientFileComponent } from './client/client-file/client-file.component';
import { TaskComponent } from './task/task.component';
import { TaskEditComponent } from './task-edit/task-edit.component';
// import { FormlyCustom } from './formly-custom/formly-custom';

import { FormlyTextareaAutoResizeComponent } from './_shared/formlyCustom/formly-textarea-auto-resize.component';
import { AutocompleteTypeComponent } from './_shared/formlyCustom/autocomplete-type.component';
import { EditorModule } from '@tinymce/tinymce-angular';
import { ClientPasswordComponent } from './client/client-password/client-password.component';
import { LayoutComponent } from '../_shared/layout/layout/layout.component';

import { MyOfficeContactComponent } from './office/office-tabs/office-contact/office-contact.component';
import { MyOfficeDocComponent } from './office/office-tabs/office-doc/office-doc.component';
import { MyOfficeQuryLinkComponent } from './office/office-tabs/office-qury-link/office-qury-link.component';
import { MyOfficeUserComponent } from './office/office-tabs/office-user/office-user.component';
import { MyOfficeInfoComponent } from './office/office-tabs/office-info/office-info.component';
import { FormControl, ValidationErrors } from '@angular/forms';
import { FormGeneratorComponent } from './office/office-tabs/form-generator/form-generator.component';
import { AttendanceComponent } from './attendance/attendance.component';
import { FormlyTimePickerMtxComponent } from './_shared/formlyCustom/formly-timePicker-mtx.component';
import { CustomSelectComponent } from './_shared/custom-form/custom-select/custom-select.component';
import { CommnetOverlayComponent } from './_shared/commnet-overlay/commnet-overlay.component';
import { CommentComponent } from './_shared/commnet-overlay/comment/comment.component';
import { SanitizeHtmlPipe } from './_shared/pipes/TtrustHtml.pipe';
import { MatInputModule } from '@angular/material/input';
import { GenericCommentComponent } from './_shared/commnet-overlay/generic-comment/generic-comment.component';
import { CommnetMailComponent } from './_shared/commnet-overlay/comment-mail/comment-mail.component';
import { ReportMonthHistoryComponent } from './_shared/commnet-overlay/report-month-history/report-month-history.component';
import { FeedbackComponent } from './feedback/feedback.component';
import { ClientSupervisorComponent } from './client/client-supervisor/client-supervisor.component';
import { FormlyAutocompleteMtxAllComponent } from './_shared/formlyCustom/formly-autocomplete-mtx-all.component';
import { NotesComponent } from './notes/notes.component';
import { ClientMonthlyFormComponent } from './client-monthly-report/client-monthly-form/client-monthly-form.component';
import { FormlyAutocompleteCheckboxMtxComponent } from './_shared/formlyCustom/autocomplete-checkboxMtx.component/formly-autocomplete-checkboxMtx';
import { FormlyAutocompleteMtxComponent } from './_shared/formlyCustom/formly-autocomplete-mtx.component';
import { FormlyNgxMatSelectComponent } from './_shared/formlyCustom/formly-ngx-mat-select.component';


import { NgxMatSelectSearchModule } from 'ngx-mat-select-search';
import { MentionModule } from 'angular-mentions';
import { MatPaginatorIntl } from '@angular/material/paginator';
import { CustomMatPaginatorIntl } from './custom-mat-paginator-intl';
import { OfficeListComponent } from './office/office-list/office-list.component';
import { OfficeTabsComponent } from './office/office-tabs/_office-tabs/office-tabs.component';
import { ClientCommentComponent } from './client/client-comment/client-comment.component';
import { StatusSelectComponent } from './_shared/status-select/status-select.component';

const routes: Routes = [{
  path: '',
  component: LayoutComponent,
  children: [
    { path: 'search-client', component: SearchClientComponent, canActivate: [AuthGuard] },
    { path: 'client-monthly-report', component: ClientMonthlyReportComponent, canActivate: [AuthGuard] },
    { path: 'client-annual-report', component: ClientAnnualReportComponent, canActivate: [AuthGuard] },
    { path: 'task', component: TaskComponent, canActivate: [AuthGuard] },
    { path: 'task/:taskId', component: TaskEditComponent, canActivate: [AuthGuard] },
    { path: 'attendance', component: AttendanceComponent, canActivate: [AuthGuard] },
    { path: 'feedback', component: FeedbackComponent, canActivate: [AuthGuard] },
    { path: 'notes', component: NotesComponent, canActivate: [AuthGuard] },
    {
      path: 'client/:id', component: ClientTabsComponent, canActivate: [AuthGuard],
      children: [
        { path: 'details', component: ClientDetailsComponent },
        { path: 'bank', component: BankDetailsComponent },
        { path: 'contacts', component: ClientContactComponent },
        { path: 'employee', component: ClientEmployeeComponent },
        { path: 'files', component: ClientFileComponent },
        { path: 'password', component: ClientPasswordComponent },
        // { path: 'support', component: ClientSupportComponent },
        { path: 'supervisor', component: ClientSupervisorComponent },
        { path: 'comment', component: ClientCommentComponent },
      ],
    },
    {
      path: 'office', component: OfficeListComponent, canActivate: [AuthGuard],
    },
    {
      path: 'office/:id',
      component: OfficeTabsComponent,
      children: [
        { path: 'info', component: MyOfficeInfoComponent },
        { path: 'contacts', component: MyOfficeContactComponent },
        { path: 'files', component: MyOfficeDocComponent },
        { path: 'users', component: MyOfficeUserComponent },
        { path: 'form-generator', component: FormGeneratorComponent },
        { path: 'password', component: ClientPasswordComponent },
        { path: '', redirectTo: 'info', pathMatch: 'full' }  // Default tab
      ]
    },
    { path: '', redirectTo: "search-client", pathMatch: 'full' },
  ]
}]


function EmailValidator(control: FormControl): ValidationErrors {
  return /^\w+([\.-]?\w+)*@\w+([\.-]?\w+)*(\.\w{2,3})+$/.test(control.value) ? null : { 'email': true };
}

function EmailValidatorMessage(err, field: FormlyFieldConfig) {
  return `"${field.formControl.value}" אינו מייל תקין`;
}

const autocompleteCheckboxMtx = {
  name: 'autocompleteCheckboxMtx',
  component: FormlyAutocompleteCheckboxMtxComponent,
  // wrappers: ['form-field']
};
const textAreaAutoResizeType = {
  name: 'textarea-auto-resize',
  component: FormlyTextareaAutoResizeComponent,
  wrappers: ['form-field']
};
// const autocompleteType = {
//   name: 'autocomplete',
//   component: AutocompleteTypeComponent,
// };
// const autocompleteTypeMtx = {
//   name: 'autocompleteMtx',
//   component: AutocompleteTypeMtxComponent,
//   // wrappers: ['form-field']
// };

const timePickerTypeMtx = {
  name: 'timePickerMtx',
  component: FormlyTimePickerMtxComponent,
  // wrappers: ['form-field']
};

const searchSelectMtxAll = {
  name: 'autocompleteCheckboxMtxAll',
  component: FormlyAutocompleteMtxAllComponent,
  // wrappers: ['form-field']
};

const formlyMNgxMatSelect = {
  name: 'formly-ngx-mat-select',
  component: FormlyNgxMatSelectComponent,
  // wrappers: ['form-field']
};

const formlyAutocompleteMtxDefault = {
  name: 'formly-autocomplete-mtx',
  component: FormlyAutocompleteMtxComponent,
  // wrappers: ['form-field']
};


@NgModule({
  providers: [
    { provide: MatPaginatorIntl, useClass: CustomMatPaginatorIntl },
    { provide: MAT_RIPPLE_GLOBAL_OPTIONS, useValue: { disabled: true } }
  ],
  declarations: [
    SanitizeHtmlPipe,

    PagesComponent,

    SearchClientComponent,
    ExportFeesDialogComponent,

    ClientDetailsComponent,
    BankDetailsComponent,
    DialogFormComponent,
    ClientEmployeeComponent,

    ClientTabsComponent,
    ClientContactComponent,
    ClientMonthlyReportComponent,
    ClientAnnualReportComponent,
    ClientFileComponent,
    ClientPasswordComponent,

    TaskComponent,
    TaskEditComponent,

    // Formly
    FormlyTextareaAutoResizeComponent,
    AutocompleteTypeComponent,
    FormlyAutocompleteMtxComponent,
    FormlyTimePickerMtxComponent,
    FormlyAutocompleteCheckboxMtxComponent,
    FormlyAutocompleteMtxAllComponent,
    FormlyNgxMatSelectComponent,

    // Custom 
    CustomSelectComponent,

    // My office
    MyOfficeContactComponent,
    MyOfficeDocComponent,
    MyOfficeQuryLinkComponent,
    MyOfficeUserComponent,
    MyOfficeInfoComponent,
    OfficeTabsComponent,

    FormGeneratorComponent,
    AttendanceComponent,
    CustomSelectComponent,
    CommnetOverlayComponent,
    CommentComponent,
    CommnetMailComponent,
    ClientSupervisorComponent,
    GenericCommentComponent,
    ReportMonthHistoryComponent,
    FeedbackComponent,
    NotesComponent,
    ClientMonthlyFormComponent,
    OfficeListComponent,
    ClientCommentComponent,
    StatusSelectComponent,
  ],
  imports: [
    CommonModule,
    SharedModule,
    MatFormFieldModule,
    MatInputModule,
    MentionModule,

    RouterModule.forChild(routes),

    FormlyModule.forRoot({
      types: [textAreaAutoResizeType, timePickerTypeMtx, autocompleteCheckboxMtx, searchSelectMtxAll, formlyMNgxMatSelect, formlyAutocompleteMtxDefault],
      validators: [
        { name: "email", validation: EmailValidator }
        ,],
      validationMessages: [
        { name: 'required', message: 'שדה חובה' },
        { name: 'email', message: EmailValidatorMessage }
      ],
    }),

    EditorModule,

    FormlyMaterialModule,
    FormlyMatDatepickerModule,
    FormlyMatToggleModule,
    NgxMatSelectSearchModule,
  ]
})
export class PagesModule { }
