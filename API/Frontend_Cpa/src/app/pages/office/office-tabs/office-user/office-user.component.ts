import { Component, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MtxDialog } from '@ng-matero/extensions/dialog';
import { MtxGridColumn } from '@ng-matero/extensions/grid';
import { ROUTE_PATH } from 'src/app/_core/consts';
import { DialogFormModel } from 'src/app/_core/models';
import { OfficeContactService } from 'src/app/_core/services/my-office/officeContact.service';
import { DialogFormComponent } from '../../../_shared/dialog-form/dialog-form.component';
import { GlobalService, UserService } from 'src/app/_core/services';

@Component({
  selector: 'app-office-user',
  templateUrl: './office-user.component.html',
  styleUrls: ['./office-user.component.scss']
})
export class MyOfficeUserComponent implements OnInit {

  private global_route = ROUTE_PATH;


  columns: MtxGridColumn[] = [];

  loading: boolean = true;
  currClient;
  contacts: any[];

  constructor(
    private officeContactService: OfficeContactService,
    private globalService: GlobalService,
    private userService: UserService,
    private mtxDialog: MtxDialog,
    public dialog: MatDialog
  ) {
  }

  ngOnInit(): void {

      this.getContact();

      this.columns = [
        { header: 'שם', field: 'name', sortable: true },
        { header: 'טלפון', field: 'phone', sortable: true },
        { header: 'מייל', field: 'emailAddress', sortable: true },
        { header: 'כתובת', field: 'address', sortable: true },
        { header: 'תעדות זהות', field: 'identityNum', sortable: true },
        { header: 'SMS', field: 'isSMS', sortable: true },
        { header: 'פעיל', field: 'isActive', sortable: true },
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
              click: (row) => this.deleteClientContact(row.userId),
            },
          ],
        },];

  }

  getContact() {
    this.loading = true;
    
    this.userService.getAll()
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
              key: 'firstName',
              props: {
                label: 'שם פרטי',
                required: true,
              },
            },
            {
              type: 'input',
              key: 'lastName',
              props: {
                label: 'שם משפחה',
                required: true,
              },
            },
            {
              type: 'input',
              key: 'identityNum',
              props: {
                label: 'תעדות זהות',
                maxLength: 9,
                minLength: 8,
              },
            },
            {
              type: 'input',
              key: 'phone',
              props: {
                label: 'טלפון',
                required: true,
                maxLength: 10,
                minLength: 10
              },
            },
            {
              type: 'input',
              key: 'emailAddress',
              props: {
                label: 'מייל',
                required: true,
              },
              validators:{
                validation: ['email'],
              }
            },
            {
              type: 'input',
              key: 'password',
              props: {
                label: 'סיסמה',
                required: true,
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
            {
              type: 'checkbox',
              key: 'isSMS',
              props: {
  
                label: 'האם מקבל סמס',
                indeterminate: false
              },
            },
            {
              className: 'col-lg-2 col-md-3',
              type: 'checkbox',
              key: 'isActive',
              props: {
  
                label: 'פעיל',
                indeterminate: false
              },
            },
            {
              type: 'select',
              key: 'userRoleId',
              props: {
                label: 'תפקיד',
                required: true,
                options: this.globalService.getTTable('UserRole')
              },
            },
          ]
        }
      ],
      isEdit: row ? true : false,
      title: row ? 'עריכת' : 'הוספת' + ' משתמש',
      url: this.global_route.users,
      propFiledNameToUpdate: 'userId',
      propFiledValue: row?.userId,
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
    this.userService.delete(officeContactId)
      .subscribe(_ => this.getContact())
  }
} 