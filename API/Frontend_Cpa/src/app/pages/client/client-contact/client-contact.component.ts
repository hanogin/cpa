import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MtxDialog } from '@ng-matero/extensions/dialog';
import { MtxGridColumn } from '@ng-matero/extensions/grid';
import { DialogFormModel } from 'src/app/_core/models';
import { ClientContactService, ClientService, MasavService, UtilService } from 'src/app/_core/services';
import { DialogFormComponent } from '../../_shared/dialog-form/dialog-form.component';
import { MatPaginator, PageEvent } from '@angular/material/paginator';

@Component({
  selector: 'app-client-contact',
  templateUrl: './client-contact.component.html',
  styleUrls: ['./client-contact.component.scss']
})
export class ClientContactComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;

  columns: MtxGridColumn[] = [];

  loading: boolean = true;
  currClient;
  search = '';
  dataTable: any[];
  filteredDataTable: any[];
  filterClients = [];
  paginatedData;
  pageSize = 20;
  pageIndex = 0;

  constructor(
    private clientService: ClientService,
    private masavService: MasavService,
    private clientContactService: ClientContactService,
    private mtxDialog: MtxDialog,
    public dialog: MatDialog,
    public utilService: UtilService,
  ) {
  }

  ngOnInit(): void {


    this.clientService.cuurentClient
      .subscribe(item => {
        if (item) {
          this.currClient = item;
          this.getContact();
        }
      })

    this.columns = [
      { header: 'שם', field: 'name', sortable: true },
      { header: 'תעודת זהות', field: 'identityNum', sortable: true },
      { header: 'טלפון', field: 'phoneNumber', sortable: true },
      { header: 'כתובת', field: 'address', sortable: true },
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
            click: (row) => this.deleteClientContact(row.clientContactId),
          },
        ],
      },];

  }


  ngAfterViewInit() {
    this.paginator.page.subscribe((event: PageEvent) => {
      this.pageIndex = event.pageIndex;
      this.pageSize = event.pageSize;
      this.updatePaginatedData();
    });
  }


  getContact() {
    this.loading = true;
    this.clientContactService.getClientContactByCLientId(this.currClient.clientId)
      .subscribe(item => {
        this.dataTable = item;
        this.filteredDataTable = item;
        this.loading = false;
        this.updatePaginatedData();
      })
  }

  onSearch() {
    this.pageIndex = 0;
    this.filteredDataTable = this.utilService.filterData(this.search, this.dataTable, this.columns);
    this.updatePaginatedData();
  }

  updatePaginatedData() {
    const startIndex = this.pageIndex * this.pageSize;
    const endIndex = startIndex + this.pageSize;
    setTimeout(() => {
      this.paginatedData = [...this.filterClients.slice(startIndex, endIndex)];
    }, 0);
  }



  addEditContact(row) {

    let data: DialogFormModel = {
      fields: [
        {
          fieldGroup: [
            {
              className: 'custom-input',
              type: 'input',
              key: 'name',
              props: {
                label: 'שם ',
                required: true,
              },
            },
            {
              className: 'custom-input',
              type: 'input',
              key: 'identityNum',
              props: {
                label: 'תעדות זהות',
                required: true,
              },
            },
            {
              className: 'custom-input',
              type: 'input',
              key: 'phoneNumber',
              props: {
                label: 'טלפון',
                required: false,
              },
            },
            {
              className: 'custom-input',
              type: 'input',
              key: 'emailAddress',
              props: {
                label: 'מייל',
                required: false,
              },
            },
            {
              className: 'custom-input',
              type: 'input',
              key: 'address',
              props: {
                label: 'כתובת',
                required: false,
              },
            },
            {
              className: 'custom-input',
              type: 'input',
              key: 'roleDesc',
              props: {
                label: 'תפקיד',
                required: false,
              },
            },
          ]
        }
      ],
      isEdit: row ? true : false,
      title: row ? 'עריכת' : 'הוספת' + ' איש קשר',
      url: 'clientContacts',
      propFiledNameToUpdate: 'clientContactId',
      propFiledValue: row?.clientContactId,
      clientId: this.currClient.clientId,
      isUpdateInside: true,
      model: row ? {
        name: row.name,
        identityNum: row.identityNum,
        phoneNumber: row.phoneNumber,
        emailAddress: row.emailAddress,
        roleDesc: row.roleDesc,
        address: row.address,
        smartCardMerkavaUserName: row.smartCardMerkavaUserName,
        smartCardMerkavaPassword: row.smartCardMerkavaPassword,
      } : null
    }
    const dialogRef = this.dialog.open(DialogFormComponent, {
      width: '550px',
      panelClass: 'create-client-model',
      data: data,
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.getContact();
      }
    });
  }

  deleteClientContact(clientContactId) {
    this.clientContactService.delete(clientContactId)
      .subscribe(_ => this.getContact())
  }
} 