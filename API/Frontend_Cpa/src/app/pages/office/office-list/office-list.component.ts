import { Component } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MtxDialog } from '@ng-matero/extensions/dialog';
import { MtxGridColumn } from '@ng-matero/extensions/grid';
import { DialogFormModel } from 'src/app/_core/models';
import { ClientService, MasavService, ClientContactService, UtilService, OfficeService } from 'src/app/_core/services';
import { DialogFormComponent } from '../../_shared/dialog-form/dialog-form.component';
import { FormGroup } from '@angular/forms';
import { FormlyFormOptions, FormlyFieldConfig } from '@ngx-formly/core';
import { ROUTE_PATH } from 'src/app/_core/consts';

@Component({
  selector: 'app-office-list',
  templateUrl: './office-list.component.html',
  styleUrls: ['./office-list.component.scss']
})
export class OfficeListComponent {


  loading: boolean = true;
  currClient;
  dataTable: any[] = [];
  columns: MtxGridColumn[] =
    [
      { header: '', field: 'action' },
      { header: 'שם', field: 'name', sortable: true },
      { header: 'מספר מייצג', field: 'misparMeyatzeg', sortable: true },
      { header: 'מספר רשיון', field: 'cpaLicence', sortable: true },
      { header: 'כתובת', field: 'address', sortable: true },
      { header: 'הערה', field: 'comment', sortable: true },
      { header: 'מייל', field: 'emailAddress', sortable: true },
      { header: 'תפקיד', field: 'roleDesc', sortable: true },
      {
        header: 'פעולות',
        field: 'operation',
        width: '180px',
        pinned: 'right',
        right: '0px',
        type: 'button',
        buttons: [
          {
            type: 'icon',
            text: 'edit',
            icon: 'edit',
            tooltip: 'עריכה',
            click: (row) => this.adddEditOffice(row),
          },
          // {
          //   type: 'icon',
          //   text: 'delete',
          //   icon: 'delete',
          //   tooltip: 'מחיקה',
          //   color: 'warn',
          //   pop: 'האם למחוק?',
          //   click: (row) => this.deleteClientContact(row.officeId),
          // },
        ],
      }
    ];


  form = new FormGroup({});
  model: any = {};
  options: FormlyFormOptions = {};
  fields: FormlyFieldConfig[] = [
    {
      fieldGroup: [
        {
          type: 'input',
          key: 'name',
          props: {
            label: 'שם',
          },
        },
        {
          type: 'input',
          key: 'misparMeyatzeg',
          props: {
            label: 'מספר מייצג',
          },
        },
        {
          type: 'input',
          key: 'cpaLicence',
          props: {
            label: 'מספר רשיון',
          },
        },
        {
          type: 'input',
          key: 'address',
          props: {
            label: 'כתובת',
          },
        },
        {
          type: 'textarea-auto-resize',
          key: 'comment',
          props: {
            label: 'הערה',
            rows: 4
          },
        },
      ]
    }
  ]

  constructor(
    private clientService: ClientService,
    private masavService: MasavService,
    private clientContactService: ClientContactService,
    private mtxDialog: MtxDialog,
    public dialog: MatDialog,
    public utilService: UtilService,
    private officeService: OfficeService,
  ) {
  }

  ngOnInit(): void {
    this.getOffice();
  }

  getOffice() {
    this.loading = true;
    this.officeService.getOfficeInfo()
      .subscribe(item => {
        
        this.dataTable = item;
        this.loading = false;
      })
  }

  // onSearch() {
  //   this.filteredDataTable = this.utilService.filterData(this.search, this.dataTable, this.columns);
  // }


  adddEditOffice(row) {

    let data: DialogFormModel = {
      fields: [
        {
          fieldGroup: [
            {
              type: 'input',
              key: 'name',
              props: {
                label: 'שם',
              },
            },
            {
              type: 'input',
              key: 'misparMeyatzeg',
              props: {
                label: 'מספר מייצג',
              },
            },
            {
              type: 'input',
              key: 'cpaLicence',
              props: {
                label: 'מספר רשיון',
              },
            },
            {
              type: 'input',
              key: 'address',
              props: {
                label: 'כתובת',
              },
            },
            {
              type: 'textarea-auto-resize',
              key: 'comment',
              props: {
                label: 'הערה',
                rows: 4
              },
            },
          ]
        }
      ],
      isEdit: row ? true : false,
      title: row ? 'עריכת' : 'הוספת' + ' משרד',
      url: ROUTE_PATH.officeInfo,
      propFiledNameToUpdate: 'officeId',
      propFiledValue: row?.officeId,
      isUpdateInside: true,
      model: row ?? null
    }
    const dialogRef = this.dialog.open(DialogFormComponent, {
      width: '550px',
      data: data,
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.getOffice();
      }
    });
  }

  deleteClientContact(officeId) {
    this.clientContactService.delete(officeId)
      .subscribe(_ => this.getOffice())
  }
}
