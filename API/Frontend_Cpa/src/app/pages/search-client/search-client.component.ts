import { Component, ViewChild, OnInit, TemplateRef } from '@angular/core';
import { ClientService, GlobalService, UserService, UtilService } from 'src/app/_core/services';
import { MtxGridColumn, MtxGridRowClassFormatter } from '@ng-matero/extensions/grid';
import { Router, UrlSerializer } from '@angular/router';
import { FormlyFormOptions } from '@ngx-formly/core';
import { FormGroup } from '@angular/forms';
import { FormlyType } from '../_shared/formlyCustom/formly.enum';
import { MatIconRegistry } from '@angular/material/icon';
import { DomSanitizer } from '@angular/platform-browser';
import { MatPaginator, PageEvent } from '@angular/material/paginator';
import { MatDialog } from '@angular/material/dialog';
import { ClientDetailsComponent } from '../client/client-details/client-details.component';
import { ExportFeesDialogComponent } from './export-fees-dialog/export-fees-dialog.component';

@Component({
  selector: 'app-search-client',
  templateUrl: './search-client.component.html',
  styleUrls: ['./search-client.component.scss']
})
export class SearchClientComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;

  formlyType = FormlyType;
  originalClients: any[];
  filterClients
  paginatedData;
  pageSize = 20;
  pageIndex = 0;

  search: string;
  subStatus: string;
  balance: string;

  firstGroup: any[string] = [];
  secondGroup: any[string] = [];

  // filter table form
  isFormVisible = false;
  form = new FormGroup({});
  options: FormlyFormOptions = {
  };
  fields = [
    {
      fieldGroupClassName: 'row',
      fieldGroup: [
        {
          className: 'col-lg-10 col-md-9',
          fieldGroupClassName: 'row',
          fieldGroup: [
            {
              className: 'col-lg-3 col-md-6',
              key: 'userSupervisorId',
              type: this.formlyType.AutocompleteCheckboxMtxAll,
              props: {
                label: 'אחראי',
                bindLabel: 'label',
                bindValue: 'value',
                selectAllOption: 'בחר הכל',
                data: this.userService.getUserKeyValue(),
              },
            },
            {
              className: 'col-lg-3 col-md-6',
              key: 'clientTypeId',
              type: this.formlyType.AutocompleteCheckboxMtxAll,
              props: {
                label: 'סוג העוסק',
                bindLabel: 'label',
                bindValue: 'value',
                selectAllOption: 'בחר הכל',
                data: this.globalDataService.getTTable('ClientType'),
              },
            },
            {
              className: 'col-lg-3 col-md-6',
              key: 'divuahMikdamotTypeId',
              type: this.formlyType.AutocompleteCheckboxMtxAll,
              props: {
                label: 'מקדמות',
                bindLabel: 'label',
                bindValue: 'value',
                selectAllOption: 'בחר הכל',
                data: this.globalDataService.getTTable('DivuachType'),
              },
            },
            {
              className: 'col-lg-3 col-md-6',
              key: 'divuahNikuimBituachLeumiTypeId',
              type: this.formlyType.AutocompleteCheckboxMtxAll,
              props: {
                bindLabel: 'label',
                bindValue: 'value',
                selectAllOption: 'בחר הכל',
                label: 'דיווח ניכויים ביטוח לאומי',
                required: false,
                data: this.globalDataService.getTTable('DivuachType'),
              },
            },
            {
              className: 'col-lg-3 col-md-6',
              key: 'divuahNikuimMasAchnasaTypeId',
              type: this.formlyType.AutocompleteCheckboxMtxAll,
              props: {
                bindLabel: 'label',
                bindValue: 'value',
                selectAllOption: 'בחר הכל',
                label: 'דיווח ניכויים מס הכנסה',
                required: false,
                data: this.globalDataService.getTTable('DivuachType'),
              },
            },
            {
              className: 'col-lg-3 col-md-6',
              key: 'scharTirchaTypeId',
              type: this.formlyType.AutocompleteCheckboxMtxAll,
              props: {
                bindLabel: 'label',
                bindValue: 'value',
                selectAllOption: 'בחר הכל',
                label: 'שכר טרחה',
                required: false,
                data: this.globalDataService.getTTable('scharTirchaType'),
              },
            },
            {
              className: 'col-lg-3 col-md-6',
              key: 'divuahMaamReportTypeId',
              type: this.formlyType.AutocompleteCheckboxMtxAll,
              props: {
                bindLabel: 'label',
                bindValue: 'value',
                selectAllOption: 'בחר הכל',
                label: 'מע"מ',
                required: false,
                data: this.globalDataService.getTTable('DivuachType'),
              },
            },
            {
              className: 'col-lg-3 col-md-6',
              key: 'isClientActive',
              type: this.formlyType.AutocompleteCheckboxMtxAll,
              props: {
                singleSelect: true,
                label: 'סטטוס לקוח',
                options: [
                  { value: 1, label: 'פעיל' },
                  { value: 0, label: 'לא פעיל' },
                ],
              },
            },
          ]
        },
        // Checkbox Column
        {
          className: 'col-lg-2 col-md-3 custom-checkbox',
          fieldGroup: [
            {
              type: 'checkbox',
              key: 'isSalary',
              props: {
                label: 'משכורות',
                indeterminate: false
              },
            },
            {
              type: 'checkbox',
              key: 'isBankReconciliations',
              props: {
                label: 'התאמות בנק',
                indeterminate: false
              },
            },
            {
              type: 'checkbox',
              key: 'isPcn',
              props: {
                label: 'pcn',
                indeterminate: false
              },
            },
          ]
        },
      ]
    },
  ];



  model: any = {};

  @ViewChild('isActiveSubsTpl', { static: true }) isActiveSubsTpl: TemplateRef<any>;

  rowClassFormatter: MtxGridRowClassFormatter = {
    //    warning: (data, index) => !data.isActive,
    pointer: (data, index) => true
    // danger: (data, index) => index === 0,
  };

  columns: MtxGridColumn[] = [];

  constructor(
    private clientService: ClientService,
    private utilService: UtilService,
    private userService: UserService,
    private globalDataService: GlobalService,
    private router: Router,
    private serializer: UrlSerializer,
    private matIconRegistry: MatIconRegistry,
    private domSanitizer: DomSanitizer,
    private dialog: MatDialog
  ) {
    this.matIconRegistry.addSvgIcon(
      'list',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/list.svg')
    );
    this.matIconRegistry.addSvgIcon(
      'user-add',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/user-add.svg')
    );
  }

  ngOnInit(): void {
    this.columns = [
      { header: '', field: 'action' },
      { header: 'שם', field: 'name', sortable: true },
      { header: 'אחראי', field: 'supervisor', sortable: true },
      { header: 'תיק מס הכנסה', field: 'tikMasHachnasaNum', sortable: true },
      { header: 'תיק ניכויים', field: 'tikNikuim', sortable: true, class: this.calcClass },
      { header: 'סוג עוסק', field: 'clientTypeDesc', sortable: true },
      { header: 'משכורות', field: 'isSalary', sortable: true },
      // { header: 'התאמות בנק', field: 'isBankReconciliations', sortable: true },
      { header: 'מע"מ', field: 'maamReportTypeDesc', sortable: true },
      // { header: 'דיווח תשלום מקדמות', field: 'advanceAmountToPaid', sortable: true },
      { header: 'דיווח מקדמות ', field: 'divuahMikdamotTypeDesc', sortable: true, class: this.calcClass },
      { header: 'דיווח ניכויים ב"ל ', field: 'divuahNikuimBituachLeumiTypeDesc', sortable: true, class: this.calcClass },
      { header: 'דיווח ניכויים מ"ה', field: 'divuahNikuimMasAchnasaTypeDesc', sortable: true, class: this.calcClass },
      { header: 'שכר טרחה', field: 'scharTirchaTypeDesc', sortable: true, class: this.calcClass },
    ];

    this.getClients();
  }

  onSearchFiltetr() {
    this.clientService.getAllByFilter(this.form.value)
      .subscribe(item => {
        this.originalClients = item;
        this.filterClients = item;
        this.updatePaginatedData();
      })
  }

  calcClass(rowData?: any, colDef?: MtxGridColumn): string {
    return "status-color-example"
  }

  onSearch() {
    this.pageIndex = 0;  // Reset pagination to the first page when search is applied

    let isFiltered = false;

    // ALl empty
    if ((this.search == '' || this.search == null) && this.subStatus == null && this.balance == null) {
      this.filterClients = this.originalClients;
      isFiltered = false;
    }

    if (this.search != '' && this.search != null) {
      this.filterClients = this.originalClients.filter(item => {
        return item.name?.includes(this.search) ||
          item.identityNum?.includes(this.search) ||
          item.tikNikuim?.includes(this.search) ||  // Add this line
          item.tikMasHachnasaNum?.includes(this.search);  // Add this line
      });
      isFiltered = true;
    }
    // if (this.subStatus !== null && this.subStatus !== undefined) {
    //   this.filterClients = isFiltered ? this.filterClients.filter(item => item.isActiveSubs == this.subStatus)
    //     : this.originalClients.filter(item => item.isActiveSubs == this.subStatus)
    //   isFiltered = true;
    // }

    // if (this.balance !== null && this.balance !== undefined) {
    //   this.filterClients = isFiltered ? this.filterClients.filter(item => this.balance ? item.balance >= 0 : item.balance < 0)
    //     : this.originalClients.filter(item => this.balance ? item.balance >= 0 : item.balance < 0)
    //   isFiltered = true;
    // }
    this.updatePaginatedData();

  }


  // Table event / New client
  goToMember(event = null) {
    if (event) {
      this.router.navigateByUrl(`pages/client/${event.rowData.clientId}/details`);
    } else {
      // New client
      //      this.router.navigateByUrl(`pages/client/0/details`);
      this.dialog.open(ClientDetailsComponent, {
        width: '75%',
        height: '80%',
        position: { right: '15%', top: '5%' },
        panelClass: ['create-client-model', 'dialog-padding'],
        data: {},
      });

    }
  }

  openNewTab(clientId) {
    const tree = this.router.createUrlTree(['/pages/dashboard'], { queryParams: { clientId: clientId } });
    window.open(window.location.origin + "/#" + this.serializer.serialize(tree), '_blank');
  }

  onChangeSecondGroup() {
    if (this.secondGroup.length > 0) {
      this.firstGroup = [];
    }

    // if more then one remove the first
    if (this.secondGroup.length > 1) {
      let secondElement = this.secondGroup[1];
      this.secondGroup = []
      this.secondGroup.push(secondElement)

    }

    this.getClients()
  }

  // Http
  getClients() {
    this.clientService.getAll(this.firstGroup ?? [], this.secondGroup)
      .subscribe(item => {
        this.originalClients = item;
        this.filterClients = item;
        this.updatePaginatedData();
      })
  }

  ngAfterViewInit() {
    this.paginator.page.subscribe((event: PageEvent) => {
      this.pageIndex = event.pageIndex;
      this.pageSize = event.pageSize;
      this.updatePaginatedData();
    });
  }

  updatePaginatedData() {
    const startIndex = this.pageIndex * this.pageSize;
    const endIndex = startIndex + this.pageSize;
    setTimeout(() => {
      this.paginatedData = [...this.filterClients.slice(startIndex, endIndex)];
    }, 0);
  }

  onRowClick(clientId) {
    this.router.navigateByUrl(`pages/client/${clientId}/details`);
  }

  openExportDialog() {
    this.dialog.open(ExportFeesDialogComponent, {
      width: '500px',
      panelClass: ['dialog-padding'],
    });
  }

  downloadClientsExcel() {
    this.clientService.exportClientsToExcel().subscribe(
      (blob: Blob) => {
        if (blob) {
          const url = window.URL.createObjectURL(blob);
          const link = document.createElement('a');
          link.href = url;
          link.download = `Clients_${new Date().getTime()}.xlsx`;
          link.click();
          window.URL.revokeObjectURL(url);
        }
      },
      (error) => {
        console.error('Error downloading file:', error);
      }
    );
  }

  statusColorMap = new Map([
    ["מלכ\"ר", "status-color-waiting-fix"],
    ["מורשה", "status-color-reported"],
    ["פטור", "status-color-reported-and-payed"],
    ["חברה", "status-color-payslip-transfered"],
    ["ללא", "default-cell-color"],
    ["דו חודשי", "status-color-bi-month"],
  ])

  getClassByStatus(status: any) {
    return this.statusColorMap.get(status) || "default-cell-color";
  }
}
