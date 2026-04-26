import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MtxDialog } from '@ng-matero/extensions/dialog';
import { MtxGridColumn } from '@ng-matero/extensions/grid';
import { DialogFormModel } from 'src/app/_core/models';
import { ApiService, ClientService, GlobalService, UserService, UtilService } from 'src/app/_core/services';
import { DialogFormComponent } from '../../_shared/dialog-form/dialog-form.component';
import { MatPaginator, PageEvent } from '@angular/material/paginator';
import { FormlyType } from '../../_shared/formlyCustom/formly.enum';

@Component({
  selector: 'app-client-supervisor',
  templateUrl: './client-supervisor.component.html',
  styleUrls: ['./client-supervisor.component.scss']
})
export class ClientSupervisorComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;

  search = '';
  dataTable: any[];
  filteredDataTable: any[];
  filterClients = [];
  paginatedData;
  pageSize = 20;
  pageIndex = 0;


  currClient
  columns: MtxGridColumn[] = [
    { header: 'אחראי', field: 'userSupervisorFullName', sortable: true },
    { header: 'תפקיד', field: 'supervisorTypeDesc', sortable: true },
    { header: 'הערה', field: 'comment', sortable: true },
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
          click: (row) => this.addEditForm(row),
        },
        {
          type: 'icon',
          text: 'delete',
          icon: 'delete',
          tooltip: 'מחיקה',
          color: 'warn',
          pop: 'האם למחוק?',
          click: (row) => this.deleteCurrent(row.clientSupervisorId),
        },
      ],
    }
  ];

  loading

  constructor(
    private clientService: ClientService,
    private mtxDialog: MtxDialog,
    public dialog: MatDialog,
    public apiService: ApiService,
    public globalService: GlobalService,
    public userService: UserService,
    public utilService: UtilService,

  ) {
  }

  ngOnInit(): void {
    this.clientService.cuurentClient
      .subscribe(item => {
        if (item) {
          this.currClient = item;
          this.getAll()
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

  getAll() {
    this.loading = true;

    this.apiService.get(`clientSupervisor/${this.clientService.currentClientValue.clientId}`)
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

  addEditForm(row) {

    let data: DialogFormModel = {
      fields: [
        {
          fieldGroup: [
            {
              type: FormlyType.AutocompleteCheckboxMtxAll,
              key: 'userSupervisorId',
              props: {
                singleSelect: true,
                label: 'שם העובד',
                required: true,
                data: this.userService.getUserKeyValue(),
              },
            },
            {
              key: 'supervisorTypeId',
              type: FormlyType.AutocompleteCheckboxMtxAll,
              defaultValue: 1,
              props: {
                singleSelect: true,
                label: 'תפקיד',
                required: true,
                data: this.globalService.getTTable('userSupervisorType'),
              },
            },
            {
              className: 'custom-textarea',
              type: 'textarea-auto-resize',
              key: 'comment',
              props: {
                label: 'הערה',
                required: false,
              },
            },
          ]
        }
      ],
      isEdit: row ? true : false,
      title: row ? 'עריכת' : 'הוספת' + ' אחראי',
      url: 'clientSupervisor',
      propFiledNameToUpdate: 'clientSupervisorId',
      propFiledValue: row?.clientSupervisorId,
      clientId: this.currClient.clientId,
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
        this.getAll();
      }
    });
  }

  deleteCurrent(clientContactId) {
    this.apiService.delete(`clientSupervisor/${clientContactId}`)
      .subscribe(item => this.getAll())
  }
}
