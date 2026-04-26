import { Component, OnInit, TemplateRef, ViewChild } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MtxDialog } from '@ng-matero/extensions/dialog';
import { MtxGridColumn } from '@ng-matero/extensions/grid';
import { DialogFormModel } from 'src/app/_core/models';
import { ClientContactService, ClientPasswordService, ClientService, UtilService } from 'src/app/_core/services';
import { DialogFormComponent } from '../../_shared/dialog-form/dialog-form.component';
import { MatPaginator, PageEvent } from '@angular/material/paginator';

@Component({
  selector: 'app-client-password',
  templateUrl: './client-password.component.html',
  styleUrls: ['./client-password.component.scss']
})
export class ClientPasswordComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;

  // Table
  toolbarTile = 'עמודות נוספות';
  columns: MtxGridColumn[];


  @ViewChild('isActiveTpl', { static: true }) isActiveTpl!: TemplateRef<any>;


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
    private clientContactService: ClientContactService,
    private clientPasswordService: ClientPasswordService,
    private mtxDialog: MtxDialog,
    public dialog: MatDialog,
    public utilService: UtilService,
  ) {
  }

  ngOnInit(): void {

    this.columns = [
      { header: 'התוכנה', field: 'softwareName', sortable: true, disabled: true },
      { header: 'שם משתמש', field: 'userName', sortable: true, disabled: true },
      { header: 'סיסמה', field: 'password', sortable: true, disabled: true },
      { header: 'שם איש הקשר', field: 'clientContactFullName', sortable: true, disabled: true },
      { header: 'לינק', field: 'link', sortable: true, disabled: true, type: 'link' },
      { header: 'הערה', field: 'comment', sortable: true, disabled: true },
      { header: 'סטטוס', field: 'status', sortable: true, disabled: true, cellTemplate: this.isActiveTpl },
      { header: 'תאריך יצירה', field: 'createDate', sortable: true, hide: true, },
      { header: 'תאריך עדכון', field: 'updateDate', sortable: true, hide: true, },
      { header: 'עודכן על ידי המשתמש', field: 'updateByUserName', sortable: true, hide: true, },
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
            click: (row) => this.addEditPassword(row),
          },
          {
            type: 'icon',
            text: 'delete',
            icon: 'delete',
            tooltip: 'מחיקה',
            color: 'warn',
            pop: 'האם למחוק?',
            click: (row) => this.deletePassword(row.clientSoftwarePasswordId),
          },
        ],
      },
    ];

    this.clientService.cuurentClient
      .subscribe(item => {
        if (item) {
          this.currClient = item;
          this.getClientPassword();
        }
      })
  }

  ngAfterViewInit() {
    this.paginator.page.subscribe((event: PageEvent) => {
      this.pageIndex = event.pageIndex;
      this.pageSize = event.pageSize;
      this.updatePaginatedData();
    });
  }


  // HTTP
  getClientPassword() {
    this.clientPasswordService.getAll(this.currClient.clientId)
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


  addEditPassword(row) {
    let data: DialogFormModel = {
      fields: [
        {
          fieldGroup: [
            {
              key: 'clientContactId',
              type: 'autocompleteMtx',
              // defaultValue: 1,
              props: {
                label: 'איש קשר',
                required: false,
                data: this.clientContactService.getClientContactByCLientKeyValue(this.currClient.clientId),
              },
            },
            {
              className: 'custom-input',
              type: 'input',
              key: 'softwareName',
              props: {
                label: 'שם התוכנה',
                required: true,
              },
            },
            {
              className: 'custom-input',
              type: 'input',
              key: 'userName',
              props: {
                label: 'שם משתמש',
                required: false,
              },
            },
            {
              className: 'custom-input',
              type: 'input',
              key: 'password',
              props: {
                label: 'סיסמה',
                required: false,
              },
            },
            {
              className: 'custom-input',
              type: 'input',
              key: 'link',
              props: {
                label: 'לינק',
                required: false,
              },
            },
            {
              className: 'custom-textarea',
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
      title: row ? 'עריכת' : 'הוספת' + ' סיסמה',
      url: 'clientSoftwarePassword',
      propFiledNameToUpdate: 'clientSoftwarePasswordId',
      propFiledValue: row?.clientSoftwarePasswordId,
      clientId: this.currClient.clientId,
      isActive: row?.isActive,
      isUpdateInside: true,
      model: row ?? null
    }
    const dialogRef = this.dialog.open(DialogFormComponent, {
      width: '550px',
      panelClass: 'create-client-model',
      data: data,
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.getClientPassword();
      }
    });
  }

  deletePassword(clientSoftwarePasswordId: number) {
    this.clientPasswordService.delete(clientSoftwarePasswordId)
      .subscribe(item => {
        this.getClientPassword();
      })
  }

  onIsAcitveChange(isActive, id) {

    this.clientPasswordService.updateIsActive(id, isActive,)
      .subscribe(item => {
        this.getClientPassword();
      })
  }
}
