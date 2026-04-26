import { Component, ViewChild, OnInit, TemplateRef } from '@angular/core';
import { MtxGridColumn, MtxGridRowClassFormatter } from '@ng-matero/extensions/grid';
import { BankService, ClientService, UtilService } from 'src/app/_core/services';
import { MatDialogRef, MAT_DIALOG_DATA, MatDialog } from '@angular/material/dialog';
import { MtxDialog } from '@ng-matero/extensions/dialog';
import { DialogFormComponent } from '../../_shared/dialog-form/dialog-form.component';
import { DialogFormModel } from 'src/app/_core/models';
import { MatPaginator, PageEvent } from '@angular/material/paginator';

@Component({
  selector: 'app-bank-details',
  templateUrl: './bank-details.component.html',
  styleUrls: ['./bank-details.component.scss']
})
export class BankDetailsComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;

  columns: MtxGridColumn[] = [];
  filteredDataTable: any[];
  dataTable: any[];
  filterClients = [];
  paginatedData;
  pageSize = 20;
  pageIndex = 0;

  currClient;

  search = '';

  loading: boolean = true;

  constructor(
    private clientService: ClientService,
    private bankService: BankService,
    private mtxDialog: MtxDialog,
    public dialog: MatDialog,
    public utilService: UtilService,
  ) { }

  ngOnInit(): void {

    this.clientService.cuurentClient
      .subscribe(item => {
        if (item) {
          this.currClient = item;
          this.getBanks();
        }
      })


    this.columns = [
      { header: 'שם הבנק', field: 'name', sortable: true },
      { header: 'שם משתמש', field: 'userName', sortable: true },
      { header: 'סיסמה', field: 'password', sortable: true },
      { header: 'לינק לבנק', field: 'link', sortable: true },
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
            click: (row) => this.addEditBank(row),
          },
          {
            type: 'icon',
            text: 'delete',
            icon: 'delete',
            tooltip: 'מחיקה',
            color: 'warn',
            pop: 'האם למחוק?',
            click: (row) => this.deleteBank(row.clientBankId),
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


  onSearch() {
    this.pageIndex = 0;
    this.filteredDataTable = this.utilService.filterData(this.search, this.dataTable, this.columns);
    this.updatePaginatedData();
  }

  getBanks() {
    this.loading = true;
    this.bankService.getBanksByClientId(this.currClient.clientId)
      .subscribe(item => {
        this.dataTable = item;
        this.filteredDataTable = item;
        this.loading = false;
        this.updatePaginatedData();
      })
  }

  updatePaginatedData() {
    const startIndex = this.pageIndex * this.pageSize;
    const endIndex = startIndex + this.pageSize;
    setTimeout(() => {
      this.paginatedData = [...this.filterClients.slice(startIndex, endIndex)];
    }, 0);
  }

  addEditBank(row) {

    let data: DialogFormModel = {
      fields: [
        {
          fieldGroup: [
            {
              className: 'custom-input',
              type: 'input',
              key: 'name',
              props: {
                label: 'שם הבנק',
                required: true,
              },
            },
            {
              className: 'custom-input',
              type: 'input',
              key: 'userName',
              props: {
                label: 'שם משתמש',
                required: true,
              },
            },
            {
              className: 'custom-input',
              type: 'input',
              key: 'password',
              props: {
                label: 'סיסמה',
                required: true,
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
          ]
        }
      ],
      isEdit: row ? true : false,
      title: row ? 'עריכת' : 'הוספת' + ' בנק',
      url: 'banks',
      propFiledNameToUpdate: 'clientBankId',
      propFiledValue: row?.clientBankId,
      clientId: this.currClient.clientId,
      isUpdateInside: true,
      model: row ? {
        name: row.name,
        userName: row.userName,
        password: row.password,
        link: row.link,
      } : null
    }
    const dialogRef = this.dialog.open(DialogFormComponent, {
      width: '550px',
      panelClass: 'create-client-model',
      data: data,
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.getBanks();
      }
    });
  }

  deleteBank(clientBankId) {
    this.bankService.deleteBank(clientBankId)
      .subscribe(_ => this.getBanks())
  }
}
