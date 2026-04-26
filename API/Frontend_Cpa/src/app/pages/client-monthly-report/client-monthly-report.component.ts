import { ChangeDetectionStrategy, Component, OnInit, QueryList, ViewChild, ViewChildren } from '@angular/core';
import { FormControl, FormGroup } from '@angular/forms';
import { MAT_MOMENT_DATE_ADAPTER_OPTIONS, MomentDateAdapter } from '@angular/material-moment-adapter';
import { DateAdapter, MAT_DATE_FORMATS, MAT_DATE_LOCALE } from '@angular/material/core';
import { MatIconRegistry } from '@angular/material/icon';
import { DomSanitizer } from '@angular/platform-browser';
import { MtxGridColumn } from '@ng-matero/extensions/grid';
import { FormlyFormOptions } from '@ngx-formly/core';
import * as moment from 'moment';
import { takeWhile } from 'rxjs';
import { ClientType, CommentType, DivuachType } from 'src/app/_core/enum';
import { CodeTablerRes, SysTable } from 'src/app/_core/models';
import { ClientService, ClientmonthReportMaamService, ClientmonthReportService, CommentOverlayService, GlobalService, UtilService } from 'src/app/_core/services';
import { slideInOutAnimation } from '../_shared/commnet-overlay/slide-in.animation';
import * as _ from 'lodash';
import { ClientMonthlyFormComponent } from './client-monthly-form/client-monthly-form.component';
import { MatPaginator, PageEvent } from '@angular/material/paginator';
import { MatSelect } from '@angular/material/select';


export const MY_FORMATS = {
  parse: {
    dateInput: 'MM/YYYY',
  },
  display: {
    dateInput: 'MM/YYYY',
    monthYearLabel: 'MMM YYYY',
    dateA11yLabel: 'LL',
    monthYearA11yLabel: 'MMMM YYYY',
  },
};

export enum SCREENTYPE {
  Sachar = 1,
  AtamaotCartisim = 2,
  TashlumimShidurim = 3,
  VAT = 4
}

@Component({
  selector: 'app-client-monthly-report',
  templateUrl: './client-monthly-report.component.html',
  styleUrls: ['./client-monthly-report.component.scss'],
  animations: [slideInOutAnimation], // Include the animation
  providers: [
    // `MomentDateAdapter` can be automatically provided by importing `MomentDateModule` in your
    // application's root module. We provide it at the component level here, due to limitations of
    // our example generation script.
    {
      provide: DateAdapter,
      useClass: MomentDateAdapter,
      deps: [MAT_DATE_LOCALE, MAT_MOMENT_DATE_ADAPTER_OPTIONS]
    },

    { provide: MAT_DATE_FORMATS, useValue: MY_FORMATS },
  ],
})
export class ClientMonthlyReportComponent implements OnInit {

  @ViewChild(ClientMonthlyFormComponent) _clientMonthlyFormComponent!: ClientMonthlyFormComponent;
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChildren('selectRef') selects!: QueryList<MatSelect>;


  commentType = CommentType;
  allFormFileds;
  reportMonthDate = moment().subtract(1, 'month').toDate()
  clientReport;
  originalClientReport;
  isLoading = false;
  search: string;
  sysTable: SysTable
  selectedColumn = '1';
  clients: any[];
  selectedClient: any[];
  selectedCounter

  paginatedData;
  pageSize = 20;
  pageIndex = 0;
  isShowForm = false;
  // search form
  form = new FormGroup({});
  model: any = {};
  options: FormlyFormOptions = {
  };
  fields = [
    {
      fieldGroupClassName: 'scrolled-row',
      fieldGroup: []
    }
  ];
  filedsDefault = [
    {
      className: 'contatiner-item',
      key: 'clientId',
      type: 'autocompleteCheckboxMtx',
      props: {
        url: 'usp_Select_ClientForDDL',
        label: 'לקוח',
        bindLabel: 'name',
      },
    },
    {
      className: 'contatiner-item',
      key: 'employeeInChargeUserId',
      type: 'autocompleteCheckboxMtx',
      props: {
        url: 'usp_Select_UserForDDL',
        label: "אחראי",
        bindLabel: 'name',
      },
    },
    {
      className: 'contatiner-item',
      key: 'isClientActive',
      type: 'select',
      props: {
        label: 'סטטוס לקוח',
        options: [
          { value: null, label: 'הכל' },
          { value: 1, label: 'פעיל' },
          { value: 0, label: 'לא פעיל' },
        ],
      },
    },
    {
      className: 'contatiner-item',
      key: 'isPcn',
      type: 'select',
      props: {
        label: 'pcn',
        options: [
          { value: null, label: 'הכל' },
          { value: 1, label: 'עם CPN' },
          { value: 0, label: 'ללא CPN' },
        ],
      },
    },
    {
      className: 'contatiner-item',
      key: 'clientTypeId',
      type: 'autocompleteCheckboxMtx',
      props: {
        data: this.globalDataService.getTTable('ClientType'),
        label: 'סוג עוסק',
        bindLabel: 'label',
      },
    },
    {
      className: 'contatiner-item',
      key: 'clientTypeId',
      type: 'autocompleteCheckboxMtx',
      props: {
        data: this.globalDataService.getTTable('ClientType'),
        label: 'סוג עוסק',
        bindLabel: 'label',
      },
    },
    {
      className: 'col-lg-2 col-md-3',
      key: 'divuahMikdamotTypeId',
      type: 'formly-autocomplete-checkboxMtx',
      props: {
        label: 'מקדמות',
        bindLabel: 'label',
        bindValue: 'value',
        selectAllOption: 'בחר הכל',
        data: this.globalDataService.getTTable('DivuachType'),
      },
    },
    {
      className: 'col-lg-2 col-md-3',
      key: 'divuahNikuimBituachLeumiTypeId',
      type: 'formly-autocomplete-checkboxMtx',
      props: {
        bindLabel: 'label',
        bindValue: 'value',
        selectAllOption: 'בחר הכל',
        label: ' דיווח ניכויים ביטוח לאומי',
        required: false,
        data: this.globalDataService.getTTable('DivuachType'),
      },
    },
    {
      className: 'col-lg-2 col-md-3',
      key: 'divuahNikuimMasAchnasaTypeId',
      type: 'formly-autocomplete-checkboxMtx',
      props: {
        bindLabel: 'label',
        bindValue: 'value',
        selectAllOption: 'בחר הכל',
        label: ' דיווח ניכויים מס הכנסה',
        required: false,
        data: this.globalDataService.getTTable('DivuachType'),
      },
    },
  ]



  isListenToFormChange = false;


  showOverlay = false;
  showFilter = false;

  selectedColumnFilter = [];

  currentMaamData;

  constructor(
    private clientmonthReportService: ClientmonthReportService,
    private clientmonthReportMaamService: ClientmonthReportMaamService,
    private globalDataService: GlobalService,
    private matIconRegistry: MatIconRegistry,
    private domSanitizer: DomSanitizer,
    private clientService: ClientService,
    private utilService: UtilService,
    private commentOverlyaService: CommentOverlayService,

  ) {
    this.matIconRegistry.addSvgIcon('chat',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/chat.svg')
    );
    this.matIconRegistry.addSvgIcon('funnel',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/funnel.svg')
    );
    this.matIconRegistry.addSvgIcon('sliders',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/sliders.svg')
    );
    this.matIconRegistry.addSvgIcon(
      'list',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/list.svg')
    );
    // this.clientmonthReportService.filterFieldsChanged.subscribe(fields => {
    //   this.allFormFileds = fields;
    // })

    // this.clientmonthReportService.searchFormChanged.subscribe((formRes: FormGroup) => {
    //   this.showFilter = Object.keys(this.form.value).length != 0;
    //   this.form = formRes;
    // })

  }


  // לא לאפשר את מסך 1 לאנשים שאין לקוחות בפרטי הלקוח משכורת
  // לקוח מסוג עוסק פטור לא רלוונטי  maamAmount maamStatusId  - לעשות לא פעיל
  // התאמות בנק התאמת כרטסים רלווני רק לחברה ומלכר  hatamotCartisimStatusId  hatamotBankStatusId

  // שכר 1
  // הנהלת חשבונות 2
  // שידורים 3
  // 4 מעמ
  reportColumnTemplate: MtxGridColumn | any = [
    { header: '', field: 'action' },
    { header: 'לקוח', field: 'clientName', sortable: true, pinned: 'left', class: 'long-name' },
    { header: 'סוג לקוח', field: 'clientTypeDesc', sortable: true },
    { header: 'אחראי', field: 'supervisor', sortable: true, class: 'long-name' },
    { header: '', field: 'comment', sortable: true },
    { header: 'הכנת שכר', field: 'sacharStatusId', sortable: true, screenType: [SCREENTYPE.Sachar] },
    { header: 'ביטוח לאומי', field: 'bituachLeumiStatusId', sortable: true, screenType: [SCREENTYPE.Sachar, SCREENTYPE.TashlumimShidurim] },
    { header: 'סכום בט"ל', field: 'bituhLeumiAmount', sortable: true, screenType: [SCREENTYPE.Sachar, SCREENTYPE.TashlumimShidurim] },
    { header: 'ניכויים', field: 'nikuimStatusId', sortable: true, screenType: [SCREENTYPE.Sachar, SCREENTYPE.TashlumimShidurim] },
    { header: 'ניכויים סכום', field: 'nikuimAmount', sortable: true, screenType: [SCREENTYPE.Sachar, SCREENTYPE.TashlumimShidurim] },
    { header: 'דיווח פנסיה', field: 'pensiaStatusId', sortable: true, screenType: [SCREENTYPE.Sachar, SCREENTYPE.TashlumimShidurim] },
    { header: 'סכום פנסיה', field: 'pensiaAmount', sortable: true, screenType: [SCREENTYPE.Sachar, SCREENTYPE.TashlumimShidurim] },
    { header: 'דיווח 100', field: 'tofes100StatusId', sortable: true, screenType: [SCREENTYPE.Sachar] },
    { header: 'מעמ', field: 'maamStatusId', sortable: true, screenType: [SCREENTYPE.TashlumimShidurim, SCREENTYPE.VAT] },
    { header: 'סכום מעמ', field: 'maamAmount', sortable: true, screenType: [SCREENTYPE.TashlumimShidurim, SCREENTYPE.VAT] },
    { header: 'מ.ה מיקדמות', field: 'mikdamotStatusId', sortable: true, screenType: [SCREENTYPE.TashlumimShidurim, SCREENTYPE.VAT] },
    { header: 'סכום מיקדמות', field: 'mikdamotAmount', sortable: true, screenType: [SCREENTYPE.TashlumimShidurim, SCREENTYPE.VAT] },
    { header: 'ניהול כספים', field: 'ksafimStatusId', sortable: true, screenType: [SCREENTYPE.AtamaotCartisim] },
    { header: 'התאמות בנק', field: 'hatamotBankStatusId', sortable: true, screenType: [SCREENTYPE.AtamaotCartisim] },
    { header: 'התאמות כרטסים', field: 'hatamotCartisimStatusId', sortable: true, screenType: [SCREENTYPE.AtamaotCartisim] },
  ];

  reportColumn: MtxGridColumn[];
  ngOnInit(): void {
    // this.currentUser = this.authenticationService.currentUserValue;
    // this.sysTable = this.localStorageService.getDataJsonParce("sysTable").sysTable

    var date = new Date(), y = date.getFullYear(), m = date.getMonth();
    var firstDay = new Date(y, m, 1);
    this.reportMonthDate = moment(firstDay).subtract(1, 'month').toDate();
    this.globalDataService.sysTableData.subscribe(item => {
      this.sysTable = item
    })
    this.reportColumn = this.reportColumnTemplate;
    this.clientService.getUserKeyValue().subscribe(item => {
      this.clients = item;
    })
    this.fields[0].fieldGroup = this.filedsDefault;
    this.isListenToFormChange = true;
    // this.filterClient([1])

    this.onSearchFormSubmit(null);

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
      this.paginatedData = [...this.clientReport.slice(startIndex, endIndex)];
    }, 0);
  }


  listenOnFormChange() {
    this.form.valueChanges
      .pipe(takeWhile(() => this.isListenToFormChange))
      .subscribe(item => {
        if (!this.utilService.areAllPropertiesNullAndUndefined(item)) {
          this.onMonthChange();
        }
      })
  }

  closeDatePicker(dp: any, event: any) {
    // get month and year from eventData and close datepicker, thus not allowing user to select date
    dp.close();
    let date = new Date(event.toDate().getFullYear(), event.toDate().getMonth(), 1)
    this.reportMonthDate = date;
    // this.reportData = [];
    this.onMonthChange(null)
  }

  onMonthChange(formData = null) {
    this.isLoading = true;
    // this.clientReport = [];
    // this.clientmonthReportService.updateSearchForm(formData);
    this.clientmonthReportService.getAll({ reportDate: this.reportMonthDate, ...formData })
      .subscribe(item => {

        // Sachar = 1,
        // AtamaotCartisim = 2,
        // Broadast = 3,
        // VAT = 4
        // Check if selected column is of type sachar
        // Helper function to check if a filter exists in the selected filters
        const hasFilter = (filter) => this.selectedColumnFilter.includes(filter);

        // Helper function to filter items based on conditions
        const filterItems = (condition) => item.filter(condition);

        // Step 1: Handle cases with exactly one selected filter
        if (this.selectedColumnFilter.length === 1) {
          const filter = parseInt(this.selectedColumnFilter[0], 10);

          if (filter === SCREENTYPE.Sachar) {
            item = filterItems(x => x.isSalary);
          } else if (filter === SCREENTYPE.VAT) {
            item = filterItems(x => x.clientTypeId === ClientType.Morshe || x.clientTypeId === ClientType.Chevra);
          } else if (filter === SCREENTYPE.AtamaotCartisim) {
            item = filterItems(x => x.clientTypeId === ClientType.Chevra || x.clientTypeId === ClientType.Malkar);
          } else if (filter === SCREENTYPE.TashlumimShidurim) {
            item = filterItems(x => x.clientTypeId !== ClientType.Ptur || (x.clientTypeId === ClientType.Ptur && x.isSalary));
          }
        } else {
          // Step 2: Handle cases with more than one selected filter
          let filteredItems = [];

          if (hasFilter(SCREENTYPE.Sachar)) {
            filteredItems = item.concat(filterItems(x => x.isSalary));
          }

          if (hasFilter(SCREENTYPE.VAT)) {
            filteredItems = item.concat(filterItems(x => x.clientTypeId === ClientType.Morshe || x.clientTypeId === ClientType.Chevra));
          }

          if (hasFilter(SCREENTYPE.AtamaotCartisim)) {
            filteredItems = item.concat(filterItems(x => x.clientTypeId === ClientType.Chevra || x.clientTypeId === ClientType.Malkar));
          }

        }
        item = item.filter((obj, index, self) => index === self.findIndex(t => t.clientId === obj.clientId));

        this.clientReport = item;
        this.originalClientReport = item;
        this.isLoading = false;
        this.updatePaginatedData();
      })
  }

  umnOnLoad() {

  }

  isDisableSelect(clientRow, currentColumn: string) {


    const currentClientDivuachTypeId: DivuachType = clientRow[currentColumn]
    let divuahByDate: DivuachType;

    // checkl if current date is zugi
    const currentMonth = this.reportMonthDate.getMonth() + 1; // Adding 1 to get a 1-12 range

    if (currentMonth == 6) {
      divuahByDate = DivuachType.ChaziShnati;
    }
    else if (currentMonth == 12) {
      divuahByDate = DivuachType.Shnati;
    }
    else if ((currentMonth % 2 === 0)) {
      divuahByDate = DivuachType.DuChodi;
    }

    return !(currentClientDivuachTypeId == DivuachType.ChadChodshi || (divuahByDate == currentClientDivuachTypeId))
  }


  isNumeric(n) {
    return !isNaN(parseFloat(n)) && isFinite(n);
  }

  onStatusStatusChange(row, propName, value) {

    if (propName == 'pensiaAmount') {
      // if length is 0 then its ok
      if (row.pensiaAmount.length == 0) {
        row[propName] = null
      }
      else if (!this.isNumeric(row.pensiaAmount.replace(/,/g, ''))) {
        row[propName] = null
        alert('מספר בלבד')
        return;
      }
    }

    row[propName] = value;
    row['reportDate'] = moment(this.reportMonthDate).format('YYYY-MM-DD')
    row.propName = propName;
    if (row.clientMonthlyReportId) {
      this.clientmonthReportService.update(row).subscribe(item => {
        this.onMonthChange();
      })
    } else {
      this.clientmonthReportService.create(row).subscribe(item => {
        this.onMonthChange();
      })
    }
  }

  onCheckboxChange(event: any, column: string): void {
    console.log(`onCheckboxChange called with: ${column}`)
    if (event.checked) {
      // Add the column to the selectedColumnFilter array if it's not already there
      if (!this.selectedColumnFilter.includes(column)) {
        this.selectedColumnFilter.push(column);
      }
    } else {
      // Remove the column from the selectedColumnFilter array if unchecked
      this.selectedColumnFilter = this.selectedColumnFilter.filter(c => c !== column);
    }
    console.log(`onCheckboxChange selectedColumnFilter: ${this.selectedColumnFilter}`)
    // Call the method to filter the data based on the selected columns
    this.filterClient(this.selectedColumnFilter);
  }



  filterClient(value) {
    this.selectedColumnFilter = value;
    // this.initSearchFildsForm(value)
    this.clientReport = [];

    // if empty then set like תשלומים ושידורים
    if (value.length == 0) {
      this.selectedColumn = SCREENTYPE.TashlumimShidurim.toString();
      value = [SCREENTYPE.TashlumimShidurim.toString()]
    }

    this.reportColumn = this.reportColumnTemplate
      .filter(x => !x.screenType || (x.screenType && x.screenType
        .filter(s => value.some(v => v == s)).length > 0))

    this.onMonthChange();
  }

  initSearchFildsForm(value: number[]) {
    this.isListenToFormChange = false;
    this.fields[0].fieldGroup = [];
    this.fields[0].fieldGroup.push(...this.filedsDefault)
    // // Init form search
    if (value.length > 0) {
      let fildsToInsert = this.allFormFileds.filter((x: any) => x.screenType.filter(s => value.some(v => v == s)).length > 0);
      this.fields[0].fieldGroup.push(...fildsToInsert);
    }

    this.listenOnFormChange();

    this.isListenToFormChange = true;
  }

  onClientChange(selectedClient = null) {

    if (this.selectedClient.length > 0) {
      this.clientReport = this.originalClientReport.filter(x => selectedClient.filter(clientId => clientId == x.clientId).length > 0)
    } else {
      this.clientReport = this.originalClientReport;
    }
    this.updatePaginatedData();
  }

  onResponsibleClientChange(selectedResponisible) {


    if (selectedResponisible.length > 0) {
      this.clientReport = this.originalClientReport.filter(x => selectedResponisible.filter(clientId => clientId == x.clientId).length > 0)
    } else {
      this.clientReport = this.originalClientReport;
    }
    this.updatePaginatedData();
  }

  onSearch() {


    let isFiltered = false;

    // ALl empty
    if (this.search == '' || this.search == null) {
      this.clientReport = this.originalClientReport;
      isFiltered = false;
    }

    if (this.search != '' && this.search != null) {
      this.clientReport = this.originalClientReport.filter(item => {
        return item.name?.includes(this.search)
      })
      isFiltered = true;
    }
    this.updatePaginatedData();
  }

  getDivuachStatus(id) {
    // warpe in try cacth
    try {
      return this.sysTable.divuachType.filter(x => x.value == id)[0].label
    } catch (error) {
      console.log('id', id)
    }
  }
  // For upload maam report file
  onFileSelected(event) {


    const files: File[] = event.target.files;
    const formData = new FormData();

    for (let i = 0; i < files.length; i++) {
      formData.append('files', files[i]);
    }

    formData.append('reportDate', moment(this.reportMonthDate).format('YYYY-MM-DD'));

    this.clientmonthReportService.uploadMaamExcel(formData)
      .subscribe(
        progress => {
          console.log(`Upload progress: ${progress}%`);
          // Handle progress updates here
        },
        error => {
          console.error('Upload error:', error);
          // Handle error
        },
        () => {
          console.log('Upload complete');
          // Handle upload completion

          alert("קבצים עלו בהצלחה")
          this.filterClient([1])

        }
      );
  }

  maamMenuClick(clientMonthlyMaamReportId: number): void {


    this.clientmonthReportMaamService.getById(clientMonthlyMaamReportId)
      .subscribe(item => {
        this.currentMaamData = item;
      })
  }

  getIconColor() {
    return "pink-icon"
  }

  onShowOverLay(clientId: number) {
    this.commentOverlyaService.setClientAndReportDate({ clientId: clientId, reportMonth: this.reportMonthDate })
    this.showOverlay = !this.showOverlay;
  }

  resetFilterFields() {

    this.filterClient([1]);
  }

  onSearchFormSubmit(formData: any) {
    this.onMonthChange(formData)
  }
}


