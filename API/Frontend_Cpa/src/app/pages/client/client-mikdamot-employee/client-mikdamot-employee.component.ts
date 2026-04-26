import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MtxDialog } from '@ng-matero/extensions/dialog';
import { MtxGridColumn } from '@ng-matero/extensions/grid';
import { DialogFormModel } from 'src/app/_core/models';
import { ClientService, GlobalService, MasavService, MikdamotEmployeeService, UtilService } from 'src/app/_core/services';
import { DialogFormComponent } from '../../_shared/dialog-form/dialog-form.component';
import { MatPaginator, PageEvent } from '@angular/material/paginator';
import { FormlyType } from '../../_shared/formlyCustom/formly.enum';

@Component({
  selector: 'app-client-mikdamot-employee',
  templateUrl: './client-mikdamot-employee.component.html',
  styleUrls: ['./client-mikdamot-employee.component.scss']
})
export class ClientEmployeeComponent implements OnInit {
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
    private globalDataService: GlobalService,
    private mikdamotEmployeeService: MikdamotEmployeeService,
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
          this.getMikdamot();
        }
      })


    this.columns = [
      { header: 'שם', field: 'employeName', sortable: true },
      { header: 'סכום', field: 'amount', sortable: true },
      { header: 'יום בחודש לתשלום', field: 'payDateDay', sortable: true },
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
            click: (row) => this.addEditMikdamot(row),
          },
          {
            type: 'icon',
            text: 'delete',
            icon: 'delete',
            tooltip: 'מחיקה',
            color: 'warn',
            pop: 'האם למחוק?',
            click: (row) => this.deleteMikdamot(row.clientMikdamotEmployeId),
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

  getMikdamot() {
    this.loading = true;
    this.mikdamotEmployeeService.getMikdamotEmployee(this.currClient.clientId)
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

  addEditMikdamot(row) {

    let data: DialogFormModel = {
      fields: [
        {
          fieldGroup: [
            {
              className: 'custom-input',
              type: 'input',
              key: 'employeName',
              props: {
                label: 'שם העובד',
                required: true,
              },
            },
            {
              className: 'custom-input',
              type: 'number',
              key: 'amount',
              props: {
                label: 'סכום',
                required: true,
              },
            },
            {
              className: 'col-2',
              key: 'payDateDay',
              type: FormlyType.AutocompleteCheckboxMtxAll,
              defaultValue: row?.payDateDay,
              props: {
                singleSelect: true,
                label: 'יום בחודש לתשלום',
                required: true,
                data: this.globalDataService.getDaysOfMOnth(),
              },
            },
          ]
        }
      ],
      isEdit: row ? true : false,
      title: row ? 'עריכת' : 'הוספת' + ' מיקדמות לעובדים',
      url: 'mikdamotEmployees',
      propFiledNameToUpdate: 'clientMikdamotEmployeId',
      propFiledValue: row?.clientMikdamotEmployeId,
      clientId: this.currClient.clientId,
      isUpdateInside: true,
      model: row ? {
        employeName: row.employeName,
        amount: row.amount,
        payDate: row.payDate,
      } : null
    }
    const dialogRef = this.dialog.open(DialogFormComponent, {
      width: '550px',
      panelClass: 'create-client-model',
      data: data,
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.getMikdamot();
      }
    });
  }

  deleteMikdamot(clientBankId) {
    this.mikdamotEmployeeService.delete(clientBankId)
      .subscribe(_ => this.getMikdamot())
  }
}
