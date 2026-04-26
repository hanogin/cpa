import { Component, OnInit, TemplateRef, ViewChild } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MtxDialog } from '@ng-matero/extensions/dialog';
import { MtxGridColumn } from '@ng-matero/extensions/grid';
import { DialogFormModel } from 'src/app/_core/models';
import { ClientService, ClientContactService, ClientPasswordService, NotificationService } from 'src/app/_core/services';
import { DialogFormComponent } from '../../../_shared/dialog-form/dialog-form.component';
import { OfficeService } from 'src/app/_core/services/my-office/office.service';
import { FormlyFieldConfig, FormlyFormOptions } from '@ngx-formly/core';
import { FormGroup } from '@angular/forms';

@Component({
  selector: 'app-office-info',
  templateUrl: './office-info.component.html',
  styleUrls: ['./office-info.component.scss']
})
export class MyOfficeInfoComponent implements OnInit {

  // Table
  toolbarTile = 'עמודות נוספות';
  columns: MtxGridColumn[];

  @ViewChild('isActiveTpl', { static: true }) isActiveTpl!: TemplateRef<any>;


  loading: boolean = true;
  currClient;
  officeInfo;
  currSelectedOfficeId;

  form = new FormGroup({});
  model: any = {};
  options: FormlyFormOptions = {};
  fields: FormlyFieldConfig[] = [
    {
      fieldGroup: [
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
    private officeService: OfficeService,
    private notificationService: NotificationService,

    private clientContactService: ClientContactService,
    private clientPasswordService: ClientPasswordService,
    private mtxDialog: MtxDialog,
    public dialog: MatDialog
  ) {
  }

  ngOnInit(): void {

    this.getOfficeInfo();
  }


  // HTTP
  getOfficeInfo() {
    this.officeService.getOfficeInfo()
      .subscribe(item => {

        this.currClient = item;

        this.form.patchValue({
          misparMeyatzeg:  item.misparMeyatzeg,
          cpaLicence:  item.cpaLicence,
          comment:  item.comment,
          address:  item.address,
       });
        this.currSelectedOfficeId = item.officeId;

        this.loading = false;
      })
  }

  createOfficeInfo() {
    let obj = this.form.value;
    this.officeService.createOfficeInfo(obj)
      .subscribe(item => {
        this.getOfficeInfo();
      })
  }

  updateOfficeInfo() {
    let obj: any = this.form.value;
    obj.officeId = this.currSelectedOfficeId;

    this.officeService.updateOfficeInfo(obj)
      .subscribe(item => {
        this.notificationService.openSnackBar("פעולה בוצעה בהצלחה");
        this.getOfficeInfo();
      })
  }
}
