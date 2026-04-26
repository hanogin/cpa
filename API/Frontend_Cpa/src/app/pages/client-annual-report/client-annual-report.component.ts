import { Component, OnInit } from '@angular/core';
import { MtxGridColumn } from '@ng-matero/extensions/grid';

import * as moment from 'moment'

import { ClientAnnualReportService } from 'src/app/_core/services';
import { DialogFormComponent } from '../_shared/dialog-form/dialog-form.component';
import { MatDialog } from '@angular/material/dialog';
import { DialogFormModel } from 'src/app/_core/models';
import { DateAdapter, MAT_DATE_FORMATS, MAT_DATE_LOCALE } from '@angular/material/core';
import { MomentDateAdapter, MAT_MOMENT_DATE_ADAPTER_OPTIONS } from '@angular/material-moment-adapter';

export const MY_FORMATS = {
  parse: {
    dateInput: 'YYYY',
  },
  display: {
    dateInput: 'YYYY',
    monthYearLabel: 'MMM YYYY',
    dateA11yLabel: 'LL',
    monthYearA11yLabel: 'MMMM YYYY',
  },
};

@Component({
  selector: 'app-client-annual-report',
  templateUrl: './client-annual-report.component.html',
  styleUrls: ['./client-annual-report.component.scss'],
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
export class ClientAnnualReportComponent implements OnInit {

  reportMonthDate = new Date();
  clientReport
  originalClientReport
  isLoading = false;
  search: string;

  // For update date hatamotBankTo and hatamotSpakimTo 
  currSelectedRow;
  currPropName;

  reportColumn: MtxGridColumn[] = [
    // { header: 'מספר', field: 'number', sortable: true, width: '20px' },
    // { header: 'עובדת', field: 'userName', sortable: true },
    { header: 'שם הלקוח', field: 'name', sortable: true },
    { header: '126  דיווח חצי שנתי', field: 'reportHaziShnati126', sortable: true },
    { header: '126 דיווח בסוף שנה', field: 'reportSofShana126', sortable: true },
    { header: '126 התקבל חזרה', field: 'itkabelHazara126', sortable: true },
    { header: '126 נשלח חתום', field: 'nishlachChatum126', sortable: true },
    { header: 'התאמות בנק -עד', field: 'hatamotBankTo', sortable: true },
    { header: 'התאמות ספקים עד', field: 'hatamotSpakimTo', sortable: true },
    { header: 'דוח כספי', field: 'reportCaspi', sortable: true },
    { header: 'פרוטוקולים', field: 'protocols', sortable: true },
    { header: 'אסיפה שנתית', field: 'asifaShnatit', sortable: true },
    { header: 'דוח מילולי', field: 'reportMiluli', sortable: true },
    { header: 'מסמכים חזרו חתומים', field: 'docReturnSign', sortable: true },
    { header: 'נשלח למס הכנסה חתום', field: 'sendToMasHachnasaSign', sortable: true },
    { header: 'נשלח לרשם חתום', field: 'sendToRashamSign', sortable: true },
    { header: 'פקודות נוספות', field: 'pkudotNosafotTransferIncom', sortable: true },
    { header: '101 נשלח', field: 'isSend101', sortable: true },
    { header: 'הערות', field: 'comment', sortable: true },
  ];


  constructor(
    private clientAnnualReportService: ClientAnnualReportService,
    public dialog: MatDialog
  ) {
  }

  ngOnInit(): void {
    // this.currentUser = this.authenticationService.currentUserValue;

    var date = new Date(), y = date.getFullYear(), m = date.getMonth();
    var firstDay = new Date(y, m, 1);
    this.reportMonthDate = moment(firstDay).subtract(1, 'year').toDate();
    this.onMonthChange(this.reportMonthDate);
  }

  closeDatePicker(dp: any, event: any) {
    // get month and year from eventData and close datepicker, thus not allowing user to select date
    dp.close();
    let date = new Date(event.toDate().getFullYear(), event.toDate().getMonth(), 1)
    this.reportMonthDate = date;
    // this.reportData = [];

    this.onMonthChange(this.reportMonthDate)
  }

  onMonthChange(value) {
    this.isLoading = true;

    // this.clientReport = [];
    this.clientAnnualReportService.getAll(moment(this.reportMonthDate).year().toString())
      .subscribe(item => {
        this.clientReport = item;
        this.originalClientReport = item;
        this.isLoading = false;
      })

    // this.reportService.getIsReportByReportMonth(moment(value).subtract(1, 'months').toDate())
    //   .subscribe(item => {
    //     this.isCurrentMonthReported = item;
    //   })
  }


  toggle(row, propName, checked) {
    row[propName] = checked;
    row['reportYear'] = moment(this.reportMonthDate).year().toString()

    if (row.clientAnnualReportId) {
      this.clientAnnualReportService.update(row)
        .subscribe(item => {
          this.onMonthChange(this.reportMonthDate);
        })
    } else {
      this.clientAnnualReportService.create(row)
        .subscribe(item => {
          this.onMonthChange(this.reportMonthDate);
        })
    }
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
  }

  editDate(row, propName, label) {

    this.currSelectedRow = row;
    this.currPropName = propName;

    let data: DialogFormModel = {
      fields: [
        {
          fieldGroup: [
            {
              type: 'datepicker',
              key: propName,
              props: {
                label: label,
                required: true,
              },
            },
          ]
        }
      ],
      isEdit: row ? true : false,
      title: row[propName] ? 'עריכת ' : 'הוספת ',
      url: '',
      propFiledNameToUpdate: 'clientMasavId',
      propFiledValue: row?.clientMasavId,
      clientId: null,
      isUpdateInside: false,
      model: row[propName] ? {
        [propName]: row[propName],
      } : null
    }
    data.title += label;

    const dialogRef = this.dialog.open(DialogFormComponent, {
      width: '550px',
      data: data,
    });

    dialogRef.afterClosed().subscribe(result => {

      if (result.isValid) {
        this.currSelectedRow[propName] = result.data[propName]
        this.currSelectedRow['reportYear'] = moment(this.reportMonthDate).year().toString()


        if (this.currSelectedRow?.clientAnnualReportId) {
          // Update
          this.clientAnnualReportService.update(this.currSelectedRow)
            .subscribe(item => this.onMonthChange(this.reportMonthDate))
        }
        else {
          // New
          this.clientAnnualReportService.create(this.currSelectedRow)
            .subscribe(item => this.onMonthChange(this.reportMonthDate))
        }
      }
    });

  }

  addEditMasav(row) {




  }
}
