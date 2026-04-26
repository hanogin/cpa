import { Component, OnInit } from '@angular/core';
import { DialogFormComponent } from '../_shared/dialog-form/dialog-form.component';
import { MatDialog } from '@angular/material/dialog';
import { MtxDialog } from '@ng-matero/extensions/dialog';
import { MtxGridColumn } from '@ng-matero/extensions/grid';
import { DialogFormModel } from 'src/app/_core/models';
import { AuthenticationService, ClientService, GlobalService, MikdamotEmployeeService, TaskService, UserService } from 'src/app/_core/services';
import { Route } from '@angular/router';
import { Router } from '@angular/router';

@Component({
  selector: 'app-task',
  templateUrl: './task.component.html',
  styleUrls: ['./task.component.scss']
})
export class TaskComponent implements OnInit {
  columns: MtxGridColumn[] = [];

  loading: boolean = true;
  currClient;
  taskList: any[];
  currentUser;

  selectedTaskStatus // For change status in table

  taskStatus;

  

  constructor(
    private clientService: ClientService,
    private authenticationService: AuthenticationService,
    private userService: UserService,
    private globalDataService: GlobalService,
    private mikdamotEmployeeService: MikdamotEmployeeService,
    private taskService: TaskService,
    private mtxDialog: MtxDialog,
    public dialog: MatDialog,
    private router: Router
  ) {
  }

  foods = [
    { id: 1, name: 'Apple' },
    { id: 2, name: 'Lemon' },
    { id: 3, name: 'Lime' },
    { id: 4, name: 'Orange', disabled: true },
    { id: 5, name: 'Strawberry' },
  ];

  ngOnInit(): void {


    this.globalDataService.getTTable('taskStatus')
      .subscribe(item => {
        this.taskStatus = item;
      })

    this.authenticationService.currentUser.subscribe(item => {
      this.currentUser = item;
    })

    this.clientService.cuurentClient
      .subscribe(item => {
        if (item) {
          this.currClient = item;
          this.getTask();
        }
      })

    this.columns = [
      { header: 'לקוח', field: 'clientFullName', sortable: true },
      { header: 'נושא', field: 'subject', sortable: true },
      { header: 'תוכן', field: 'body', sortable: true },
      { header: 'תאריך הוספה', field: 'createDate', sortable: true },
      // { header: 'סיום מתוכנן', field: 'dueDate', sortable: true },
      { header: 'תאריך סיום', field: 'endDate', sortable: true },
      { header: 'נפתח ע"י', field: 'openBuUser', sortable: true },
      { header: 'סטטוס', field: 'taskStatusDesc', sortable: true },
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
            click: (row) => this.addEdit(row),
          },
          {
            type: 'icon',
            icon: 'launch',
            tooltip: 'מעבר לדיון',
            click: (row) => this.goToDiscussion(row),
          },
          {
            type: 'icon',
            text: 'delete',
            icon: 'delete',
            tooltip: 'מחיקה',
            color: 'warn',
            pop: 'האם למחוק?',
            click: (row) => this.deleteTask(row.clientMikdamotEmployeId),
          },
        ],
      },];

    this.getTask();
  }

  getTask() {
    this.loading = true;
    this.taskService.getAll()
      .subscribe(item => {
        this.taskList = item;
        this.loading = false;
      })
  }


  addEdit(row) {

    let data: DialogFormModel = {
      fields: [
        {
          fieldGroup: [
            {
              className: 'col-lg-2 col-md-3',
              key: 'clientId',
              type: 'select',
              props: {
                label: 'לקוח',
                required: true,
                options: this.clientService.getUserKeyValue(),
              },
            },
            // {
            //   type: 'datepicker',
            //   key: 'startDate',
            //   props: {
            //     label: 'תאריך התחלה',
            //     required: true,
            //   },
            // },
            // {
            //   type: 'datepicker',
            //   key: 'dueDate',
            //   props: {
            //     label: 'תאריך סיום',
            //     required: true,
            //   },
            // },
            {
              type: 'input',
              key: 'subject',
              props: {
                label: 'נושא',
                required: true,
              },
            },
            {
              type: 'textarea-auto-resize',
              key: 'body',
              props: {
                label: 'גוף ההודעה',
                required: true,
                rows: 4
              },
            },
          ]
        }
      ],
      isEdit: row ? true : false,
      title: row ? 'עריכת' : 'הוספת' + ' משימה',
      url: 'tasks',
      propFiledNameToUpdate: 'taskId',
      propFiledValue: row?.taskId,
      openByUserId: this.currentUser.userId,
      // clientId: this.currClient.clientId,
      isUpdateInside: true,
      model: row ? row
        : null
    }
    const dialogRef = this.dialog.open(DialogFormComponent, {
      width: '550px',
      data: data,
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.getTask();
      }
    });
  }

  deleteTask(clientBankId) {
    this.mikdamotEmployeeService.delete(clientBankId)
      .subscribe(_ => this.getTask())
  }

  goToDiscussion(row) {
    this.router.navigateByUrl(`pages/task/${row.taskId}`);
  }

  onTaskStatusChange(){
    
  }
}
