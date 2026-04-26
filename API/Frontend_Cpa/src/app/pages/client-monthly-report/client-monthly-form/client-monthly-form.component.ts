import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { MatIconRegistry } from '@angular/material/icon';
import { DomSanitizer } from '@angular/platform-browser';
import { FormlyFormOptions } from '@ngx-formly/core';
import { ClientmonthReportService, ClientmonthReportMaamService, GlobalService, ClientService, UtilService, CommentOverlayService, UserService } from 'src/app/_core/services';
import { FormlyType } from '../../_shared/formlyCustom/formly.enum';
import { of } from 'rxjs';

@Component({
  selector: 'app-client-monthly-form',
  templateUrl: './client-monthly-form.component.html',
  styleUrls: ['./client-monthly-form.component.scss']
})
export class ClientMonthlyFormComponent implements OnInit {

  // event emitter on form change with all the data
  @Output() formChange = new EventEmitter<any>();

  // form 
  formlyType = FormlyType;
  isShowForm = false;
  form = new FormGroup({});
  model: any = {};
  options: FormlyFormOptions = {
  };
  fields: any[];

  constructor(
    private clientmonthReportService: ClientmonthReportService,
    private clientmonthReportMaamService: ClientmonthReportMaamService,
    private globalDataService: GlobalService,
    private matIconRegistry: MatIconRegistry,
    private domSanitizer: DomSanitizer,
    private clientService: ClientService,
    private utilService: UtilService,
    private commentOverlyaService: CommentOverlayService,
    private userService: UserService,
  ) {
    this.matIconRegistry.addSvgIcon(
      'list',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/list.svg')
    );
  }

  ngOnInit(): void {
    this.initForm();
  }

  onSubmit() {
    this.formChange.emit(this.form.value);
  }


  private initForm() {
    this.fields = [
      {
        fieldGroupClassName: 'row',
        fieldGroup: [
          {
            className: 'col-lg-3 col-md-6',
            key: 'clientId',
            type: this.formlyType.AutocompleteCheckboxMtxAll,
            props: {
              label: 'לקוח',
              data: this.clientService.getUserKeyValue(),
            },
          },
          {
            className: 'col-lg-3 col-md-6',
            key: 'employeeInChargeUserId',
            type: this.formlyType.AutocompleteCheckboxMtxAll,
            props: {
              label: 'אחראי',
              data: this.userService.getUserKeyValue(),
            },
          },
          {
            key: 'isClientActive',
            className: 'col-lg-3 col-md-6',
            type: this.formlyType.AutocompleteCheckboxMtxAll,
            props: {
              singleSelect: true,
              label: 'סטטוס לקוח',
              data: of([
                { value: 1, label: 'פעיל' },
                { value: 0, label: 'לא פעיל' },
              ]),
            },
          },
          {
            className: 'col-lg-3 col-md-6',
            key: 'isPcn',
            type: this.formlyType.AutocompleteCheckboxMtxAll,
            props: {
              singleSelect: true,
              label: 'pcn',
              selectAllOption: 'בחר הכל',
              data: of([
                { value: 1, label: 'עם CPN' },
                { value: 0, label: 'ללא CPN' },
              ]),
            },
          },
          {
            className: 'col-lg-3 col-md-6',
            key: 'clientTypeId',
            type: this.formlyType.AutocompleteCheckboxMtxAll,
            props: {
              label: 'סוג עוסק',
              data: this.globalDataService.getTTable('ClientType'),
            },
          },
          {
            className: 'col-lg-3 col-md-6',
            key: 'divuahMikdamotTypeId',
            type: this.formlyType.AutocompleteCheckboxMtxAll,
            props: {
              label: 'מקדמות',
              selectAllOption: 'בחר הכל',
              data: this.globalDataService.getTTable('DivuachType'),
            },
          },
          {
            className: 'col-lg-3 col-md-6',
            key: 'divuahNikuimBituachLeumiTypeId',
            type: this.formlyType.AutocompleteCheckboxMtxAll,
            props: {
              label: 'דיווח ניכויים ביטוח לאומי',
              data: this.globalDataService.getTTable('DivuachType'),
            },
          },
          {
            className: 'col-lg-3 col-md-6',
            key: 'divuahNikuimMasAchnasaTypeId',
            type: this.formlyType.AutocompleteCheckboxMtxAll,
            props: {
              label: ' דיווח ניכויים מס הכנסה',
              data: this.globalDataService.getTTable('DivuachType'),
            },
          },
          {
            className: 'col-lg-3 col-md-6',
            key: 'divuahMaamReportTypeId',
            type: this.formlyType.AutocompleteCheckboxMtxAll,
            props: {
              label: 'דיווח מעם',
              data: this.globalDataService.getTTable('DivuachType'),
            },
          },
          {
            className: 'col-lg-3 col-md-6',
            key: 'nikuimStatusId',
            type: this.formlyType.AutocompleteCheckboxMtxAll,
            props: {
              label: 'ניכויים',
              data: this.globalDataService.getTTable('NikuimStatus'),
            },
          },
          {
            className: 'col-lg-3 col-md-6',
            key: 'pensiaStatusId',
            type: this.formlyType.AutocompleteCheckboxMtxAll,
            props: {
              label: 'פנסייה',
              data: this.globalDataService.getTTable('PensiaStatus'),
            },
          },
          {
            className: 'col-lg-3 col-md-6',
            key: 'tofes100StatusId',
            type: this.formlyType.AutocompleteCheckboxMtxAll,
            props: {
              label: 'טופס 100',
              data: this.globalDataService.getTTable('Tofes100Status'),
            },
          },
          {
            className: 'col-lg-3 col-md-6',
            key: 'sacharStatusId',
            type: this.formlyType.AutocompleteCheckboxMtxAll,
            props: {
              label: 'שכר',
              data: this.globalDataService.getTTable('SacharStatus'),
            },
          },
          {
            className: 'col-lg-3 col-md-6',
            key: 'bituachLeumiStatusId',
            type: this.formlyType.AutocompleteCheckboxMtxAll,
            props: {
              label: 'ביטוח לאומי',
              data: this.globalDataService.getTTable('BituachLeumiStatus'),
            },
          },
          {
            className: 'col-lg-3 col-md-6',
            key: 'mikdamotStatusId',
            type: this.formlyType.AutocompleteCheckboxMtxAll,
            props: {
              label: 'מיקדמות',
              data: this.globalDataService.getTTable('MikdamotStatus'),
            },
          },
          {
            className: 'col-lg-3 col-md-6',
            key: 'maamStatusId',
            type: this.formlyType.AutocompleteCheckboxMtxAll,
            props: {
              label: 'סטטוס מעמ',
              data: this.globalDataService.getTTable('MaamStatus'),
            },
          },
          {
            className: 'col-lg-3 col-md-6',
            key: 'hatamotCartisimStatusId',
            type: this.formlyType.AutocompleteCheckboxMtxAll,
            props: {
              label: 'התאמות כרטיסים',
              data: this.globalDataService.getTTable('HatamotCartisimStatus'),
            },
          },
          {
            className: 'col-lg-3 col-md-6',
            key: 'hatamotBankStatusId',
            type: this.formlyType.AutocompleteCheckboxMtxAll,
            props: {
              label: 'התאמות בנק',
              data: this.globalDataService.getTTable('HatamotBankStatus'),
            },
          },
          {
            className: 'col-lg-3 col-md-6',
            key: 'ksafimStatusId',
            type: this.formlyType.AutocompleteCheckboxMtxAll,
            props: {
              label: 'כספים',
              data: this.globalDataService.getTTable('KsafimStatus'),
            },
          },
        ]
      }
    ];
  }
}
