import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MtxGridColumn } from '@ng-matero/extensions/grid';
import { UserRole } from 'src/app/_core/enum';
import { DialogFormModel, User } from 'src/app/_core/models';
import {
  AttendanceService,
  AuthenticationService,
  ClientService,
  GlobalService,
  UserService,
} from 'src/app/_core/services';
import { DialogFormComponent } from '../_shared/dialog-form/dialog-form.component';
import { FormlyFieldConfig, FormlyFormOptions } from '@ngx-formly/core';
import { FormGroup } from '@angular/forms';
import { MatAccordion } from '@angular/material/expansion';
import * as moment from 'moment'
import { MatIconRegistry } from '@angular/material/icon';
import { DomSanitizer } from '@angular/platform-browser';
import { FormlyType } from '../_shared/formlyCustom/formly.enum';
import { MatPaginator, PageEvent } from '@angular/material/paginator';
import { map } from 'rxjs/operators';


@Component({
  selector: 'app-attendance',
  templateUrl: './attendance.component.html',
  styleUrls: ['./attendance.component.scss'],
})
export class AttendanceComponent implements OnInit {
  userRole = UserRole;
  currUser: User;
  users = [];

  form = {
    selectedClient: 0,
    date: new Date(),
  };

  loading: boolean = true;
  columns: MtxGridColumn[] = [
    { header: 'לקוח', field: 'clientName', sortable: true },
    { header: 'עובד', field: 'userFullName', sortable: true },
    { header: 'סוג עבודה', field: 'generalTaskDesc', sortable: true },
    { header: 'תאריך', field: 'date', sortable: true },
    { header: 'יום', field: 'dayName', sortable: true },
    { header: 'התחלה', field: 'startTime', sortable: true },
    { header: 'סיום', field: 'endTime', sortable: true },
    { header: 'שעות', field: 'hourSum', sortable: true },
    { header: 'הערה', field: 'comment', sortable: true },
    { header: 'נערך ידנית', field: 'isManuallyUpdated' },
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
          click: (row) => this.addEdit(row),
        },
        {
          type: 'icon',
          text: 'delete',
          icon: 'delete',
          color: 'warn',
          pop: 'האם למחוק?',
          click: (row) => this.delete(row.userAttendanceId),
        },
      ],
    },
  ];
  data = [];
  hourSum;

  formAddAttendence = new FormGroup({});
  addAttendenceFormOptions?: FormlyFormOptions;
  addAttendenceFormfields: FormlyFieldConfig[];
  modelAddAttendenceForm: any = {};

  stopBtnText = 'שעון כבוי';
  startBtnText = 'שעון רץ';
  isAttendenceStart = false;
  isReqFinish = false;

  isActiveAttendence = false;

  paginatedData;
  pageSize = 20;
  pageIndex = 0;

  workDaysInMonth: number = 0;
  actualWorkDays: number = 0;

  isExporting = false;

  @ViewChild(MatAccordion) accordion: MatAccordion;
  @ViewChild(MatPaginator) paginator: MatPaginator;

  displayFilterRow = false;
  searchByDate = {
    fromDate: moment().startOf('month').toDate(),
    toDate: moment().endOf('month').toDate()
  }

  constructor(
    private authenticationService: AuthenticationService,
    private userService: UserService,
    private clientService: ClientService,
    private globalService: GlobalService,
    private attendanceService: AttendanceService,
    public dialog: MatDialog,
    private matIconRegistry: MatIconRegistry,
    private domSanitizer: DomSanitizer,
  ) {
    this.matIconRegistry.addSvgIcon(
      'play',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/play.svg')
    );
    this.matIconRegistry.addSvgIcon(
      'stop',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/stop.svg')
    );
    this.matIconRegistry.addSvgIcon(
      'list',
      this.domSanitizer.bypassSecurityTrustResourceUrl('assets/list.svg')
    );
  }

  ngOnInit(): void {
    this.authenticationService.currentUser.subscribe((item) => {
      if (!item) return;

      this.currUser = item;

      this.userService.getUserKeyValue().subscribe((item) => {
        this.users = item;
        this.form.selectedClient = this.users.filter(
          (x) => (x.userId = this.currUser.userId)
        )[0].userId;

        this.getAttendance();
        this.initAddAttendenceForm();
      });
    });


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
      this.paginatedData = [...this.data.slice(startIndex, endIndex)];
    }, 0);
  }


  initAddAttendenceForm() {
    this.addAttendenceFormfields = [
      {
        fieldGroupClassName: 'row',
        fieldGroup: [
          {
            className: 'col',
            type: FormlyType.AutocompleteCheckboxMtxAll,
            key: 'clientId',
            props: {
              singleSelect: true,
              label: 'לקוח',
              required: true,
              data: this.clientService.getUserKeyValue().pipe(
                map(clients => clients.filter(client => !client.name || !client.name.includes('יעל גינזבורג')))
              ),
            },
          },
          {
            className: 'col',
            type: FormlyType.AutocompleteCheckboxMtxAll,
            key: 'generalTaskId',
            defaultValue: 1,
            props: {
              singleSelect: true,
              label: 'סוג עבודה',
              required: true,
              data: this.globalService.getTTable('GeneralTask').pipe(
                map(tasks => tasks.filter(task => task.label !== 'שונות' ))
              ),
            },
          },
          {
            className: 'col custom-input',
            type: 'input',
            key: 'comment',
            props: {
              label: 'הערה',
            },
          },
        ],
      },
    ];
  }

  startEndAttendence() {
    // Change button
    this.isActiveAttendence = !this.isActiveAttendence;
    // Disable button
    this.isReqFinish = true;
    // Update DB

    if (this.isActiveAttendence) {
      this.attendanceService
        .postStart(this.formAddAttendence.value)
        .subscribe((item) => {
          this.getAttendance();
          this.isReqFinish = false;
        });
    } else {
      // put - end
      this.attendanceService.putEnd().subscribe((item) => {
        this.getAttendance();
        this.isReqFinish = false;
      });
    }

    //   Load list

    // Reset form
    // Enable button
  }

  // Http
  getAttendance() {
    this.loading = true;
    this.data = [];

    this.attendanceService.getAll(this.searchByDate,  this.form.selectedClient ).subscribe((item) => {
      this.loading = false;

      this.data = item;

      let hourSum = item.map(obj => obj.hourSum);
      this.sumHours(hourSum)
      this.calculateWorkDaysInMonth();
      this.calculateActualWorkDays();
      this.getStatusOfActiveAttendence();
      this.updatePaginatedData();
    });
  }

  onUserSelectionChange() {
    this.getAttendance();
  }

  addEdit(row) {
    let data: DialogFormModel = {
      fields: [
        {
          fieldGroup: [
            {
              type: FormlyType.AutocompleteCheckboxMtxAll,
              key: 'userId',
              props: {
                singleSelect: true,
                label: 'עובד',
                required: true,
                data: this.userService.getUserKeyValue(),
              },
            },
            {
              type: FormlyType.AutocompleteCheckboxMtxAll,
              key: 'clientId',
              props: {
                singleSelect: true,
                label: 'לקוח',
                required: true,
                data: this.clientService.getUserKeyValue(),
              },
            },
            {
              type: FormlyType.AutocompleteCheckboxMtxAll,
              key: 'generalTaskId',
              defaultValue: 1,
              props: {
                singleSelect: true,
                label: 'סוג עבודה',
                required: true,
                data: this.globalService.getTTable('GeneralTask'),
              },
            },
            {
              className: 'custom-date-picker-padding',
              type: 'datepicker',
              key: 'date',
              props: {
                label: 'תאריך',
                required: true,
              },
            },
            {
              className: 'custom-date-picker-padding',
              type: 'timePickerMtx',
              key: 'startTime',
              props: {
                label: 'שעת התחלה',
                required: true,
              },
            },
            {
              className: 'custom-date-picker-padding',
              type: 'timePickerMtx',
              key: 'endTime',
              props: {
                label: 'שעת סיום',
                required: true,
              },
            },
            {
              className: 'custom-textarea',
              type: 'textarea-auto-resize',
              key: 'comment',
              props: {
                label: 'הערה',
                rows: 4,
              },
            },
          ],
        },
      ],
      isEdit: row ? true : false,
      title: row ? 'עריכת' : 'הוספת' + ' נוכחות',
      url: 'attendance',
      propFiledNameToUpdate: 'userAttendanceId',
      propFiledValue: row?.userAttendanceId,
      // clientId: this.currClient.clientId,
      isUpdateInside: true,
      model: row ?? null,
    };
    const dialogRef = this.dialog.open(DialogFormComponent, {
      width: '550px',
      panelClass: 'create-client-model',
      data: data,
    });

    dialogRef.afterClosed().subscribe((result) => {
      if (result) {
        this.getAttendance();
      }
    });
  }

  delete(clientBankId) {
    this.attendanceService
      .delete(clientBankId)
      .subscribe((_) => this.getAttendance());
  }

  getStatusOfActiveAttendence() {
    let activeAttendence: any = this.data.filter((x) => x.endTime === '');
    this.updatePaginatedData();
    if (activeAttendence?.length > 1) {
      alert('More then 1 active row exist');
      this.isActiveAttendence = false;
      return;
    }

    if (activeAttendence?.length == 1) {
      activeAttendence = activeAttendence[0];
      this.formAddAttendence.patchValue({
        clientId: activeAttendence.clientId,
        generalTaskId: activeAttendence.generalTaskId,
        cliecommentntId: activeAttendence.comment,
      });

      this.isActiveAttendence = true;
    }
  }

  toggleFilterRow() {
    this.displayFilterRow = !this.displayFilterRow;
  }

  sumHours(hoursList) {
    let totalMinutes = 0;

    // Loop through each hour in the list
    hoursList.forEach(hour => {
      // Split the hour into hours and minutes
      const [hours, minutes] = hour.split(':').map(Number);

      // Convert hours to minutes and add to total
      totalMinutes += hours * 60 + minutes;
    });

    // Convert total minutes back to hours and minutes
    const hours = Math.floor(totalMinutes / 60);
    const minutes = totalMinutes % 60;

    // Return the total as HH:mm format
    this.hourSum = `${String(hours).padStart(2, '0')}:${String(minutes).padStart(2, '0')}`;
  }

  // Convert time format (HH:mm) to decimal format
  convertTimeToDecimal(timeString: string): string {
    if (!timeString || timeString === '') return '0.00';

    const [hours, minutes] = timeString.split(':').map(Number);
    const decimal = hours + (minutes / 60);
    return decimal.toFixed(2);
  }

  // Calculate actual work days from attendance records
  calculateActualWorkDays() {
    // Use a Set to track unique days to avoid counting multiple entries on the same day
    const workDays = new Set();

    // Count unique days from the attendance data
    this.data.forEach((record) => {
      // Convert the date to a standard format to ensure consistent comparison
      const dateStr = moment(record.date).format('YYYY-MM-DD');
      workDays.add(dateStr);
    });

    this.actualWorkDays = workDays.size;
  }

  // Calculate business days in the date range (excluding Friday and Saturday)
  calculateWorkDaysInMonth() {
    if (!this.searchByDate.fromDate || !this.searchByDate.toDate) {
      return;
    }

    // Calculate business days in the month (excluding Friday and Saturday)
    const startDate = moment(this.searchByDate.fromDate);
    const endDate = moment(this.searchByDate.toDate);

    // Reset count
    this.workDaysInMonth = 0;

    // Loop through each day in the date range
    for (
      let day = startDate.clone();
      day.isSameOrBefore(endDate);
      day.add(1, 'days')
    ) {
      // Skip Friday (5) and Saturday (6)
      const dayOfWeek = day.day();
      if (dayOfWeek !== 5 && dayOfWeek !== 6) {
        this.workDaysInMonth++;
      }
    }
  }

  exportToExcel() {
    this.isExporting = true;
    this.attendanceService.exportToExcel().subscribe(
      (response) => {
        this.isExporting = false;
        // Create blob from response
        const blob = new Blob([response.body], { type: response.headers.get('content-type') || 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
        // Get filename from content-disposition header or use default
        const contentDisposition = response.headers.get('content-disposition');
        let filename = 'Attendance.xlsx';
        if (contentDisposition) {
          const matches = /filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/.exec(contentDisposition);
          if (matches != null && matches[1]) {
            filename = matches[1].replace(/['"]/g, '');
          }
        }
        // Create download link and trigger download
        const url = window.URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = filename;
        link.click();
        window.URL.revokeObjectURL(url);
      },
      (error) => {
        this.isExporting = false;
        console.error('Error exporting to Excel:', error);
        alert('שגיאה בייצוא לאקסל');
      }
    );
  }
}
