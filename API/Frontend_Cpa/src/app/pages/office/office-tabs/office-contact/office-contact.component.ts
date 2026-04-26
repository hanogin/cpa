import { Component, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MtxDialog } from '@ng-matero/extensions/dialog';
import { MtxGridColumn } from '@ng-matero/extensions/grid';
import { DialogFormModel } from 'src/app/_core/models';
import { ClientService, MasavService, ClientContactService } from 'src/app/_core/services';
import { DialogFormComponent } from '../../../_shared/dialog-form/dialog-form.component';
import { OfficeContactService } from 'src/app/_core/services/my-office/officeContact.service';
import { ROUTE_PATH } from 'src/app/_core/consts';

@Component({
  selector: 'app-office-contact',
  templateUrl: './office-contact.component.html',
  styleUrls: ['./office-contact.component.scss']
})
export class MyOfficeContactComponent implements OnInit {

  private global_route = ROUTE_PATH;


  columns: MtxGridColumn[] = [];

  loading: boolean = true;
  currClient;
  contacts: any[];

  constructor(
    private officeContactService: OfficeContactService,
    private mtxDialog: MtxDialog,
    public dialog: MatDialog
  ) {
  }

  ngOnInit(): void {

      this.getContact();

      this.columns = [
        { header: 'שם', field: 'name', sortable: true },
        { header: 'תעודת זהות', field: 'identityNum', sortable: true },
        { header: 'טלפון', field: 'phoneNumber', sortable: true },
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
              click: (row) => this.addEditContact(row),
            },
            {
              type: 'icon',
              text: 'delete',
              icon: 'delete',
              tooltip: 'מחיקה',
              color: 'warn',
              pop: 'האם למחוק?',
              click: (row) => this.deleteClientContact(row.officeContactId),
            },
          ],
        },];

  }

  getContact() {
    this.loading = true;
    
    this.officeContactService.getOfficeContact()
      .subscribe(item => {
        this.contacts = item;
        this.loading = false;
      })
  }


  addEditContact(row) {

    let data: DialogFormModel = {
      fields: [
        {
          fieldGroup: [
            {
              type: 'input',
              key: 'name',
              props: {
                label: 'שם ',
                required: true,
              },
            },
            {
              type: 'input',
              key: 'identityNum',
              props: {
                label: 'תעדות זהות',
              },
            },
            {
              type: 'input',
              key: 'phoneNumber',
              props: {
                label: 'טלפון',
                required: false,
              },
            },
            {
              type: 'input',
              key: 'emailAddress',
              props: {
                label: 'מייל',
                required: false,
              },
            },
            {
              type: 'input',
              key: 'roleDesc',
              props: {
                label: 'תפקיד',
                required: false,
              },
            },
            {
              type: 'input',
              key: 'address',
              props: {
                label: 'כתובת',
                required: false,
              },
            },
          ]
        }
      ],
      isEdit: row ? true : false,
      title: row ? 'עריכת' : 'הוספת' + ' איש קשר',
      url: this.global_route.officeContact,
      propFiledNameToUpdate: 'officeContactId',
      propFiledValue: row?.officeContactId,
      isUpdateInside: true,
      model: row ?? null
    }
    const dialogRef = this.dialog.open(DialogFormComponent, {
      width: '550px',
      data: data,
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.getContact();
      }
    });
  }

  deleteClientContact(officeContactId) {
    this.officeContactService.delete(officeContactId)
      .subscribe(_ => this.getContact())
  }
} 