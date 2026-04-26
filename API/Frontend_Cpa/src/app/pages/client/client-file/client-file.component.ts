import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MatMenuTrigger } from '@angular/material/menu';
import { MatPaginator, PageEvent } from '@angular/material/paginator';
import { MtxDialog } from '@ng-matero/extensions/dialog';
import { MtxGridColumn } from '@ng-matero/extensions/grid';
import { ClientFileService, ClientService, MasavService, UtilService } from 'src/app/_core/services';

@Component({
  selector: 'app-client-file',
  templateUrl: './client-file.component.html',
  styleUrls: ['./client-file.component.scss']
})
export class ClientFileComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;

  currClient;

  file; // Variable to store file
  fileComment;

  formModel = {
    comment: '',
    fileTypeId: 1
  };

  fileProp = {
    fileAsBase: '',
    fileName: '',
    fileType: ''
  };

  // File table
  search = '';
  dataTable: any[]
  filteredDataTable: any[];
  filterClients = [];
  paginatedData;
  pageSize = 20;
  pageIndex = 0;

  columns: MtxGridColumn[] = [
    { header: 'מספר', field: 'index', sortable: true, width: '20px' },
    { header: 'שם הקובץ', field: 'fileName', sortable: true },
    { header: 'תאריך יצירה', field: 'createDate', sortable: true },
    { header: 'הערה', field: 'comment', sortable: true, },
    {
      header: 'פעולות',
      field: 'operation',
      width: '160px',
      type: 'button',
      buttons: [
        {
          type: 'icon',
          text: 'download',
          icon: 'download',
          tooltip: 'הורדה',
          class: 'approve-color',
          click: (rowData) => {
            this.clientFileService.downloadFileById(rowData.clientFileId)
          },
        },
        {
          type: 'icon',
          text: 'edit',
          icon: 'edit',
          color: 'primary',
          tooltip: 'עריכה',
          click: (rowData) => {
          },
        },
        {
          type: 'icon',
          text: 'delete',
          icon: 'delete',
          tooltip: 'הסרה',
          class: 'error-color',
          // disabled: (rowData) => !this.selectedClientModel,
          click: (rowData) => {
            this.mtxDialog.confirm(
              `האם להסיר את הקובץ?`,
              '',
              () => {
                this.clientFileService.deleteFile(rowData.clientFileId)
                  .subscribe(item => {
                    this.getFiles();
                  })
              }
            );
          }
        },
      ]
    }
  ];

  @ViewChild("fileInput", { static: false }) fileInput: ElementRef;
  @ViewChild(MatMenuTrigger) menuTrigger: MatMenuTrigger | undefined;



  constructor(
    private clientService: ClientService,
    private clientFileService: ClientFileService,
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
          this.getFiles();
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


  // File
  onUpload() {

    let file = {
      clientId: this.currClient.clientId,
      comment: this.formModel.comment,
      fileAsBase: this.fileProp.fileAsBase,
      fileName: this.file.name,
      fileType: this.fileProp.fileType
    };

    this.clientFileService.uploadFile(file)
      .subscribe(item => {
        this.resetSelectedFile()
        this.getFiles();
      })
  }

  resetSelectedFile() {
    this.file = null;
    this.fileProp = {} as any;
    this.fileInput.nativeElement.value = "";
  }

  onChange(event) {
    this.file = event.target.files[0];

    let reader = new FileReader();
    reader.onload = () => {

      this.fileProp.fileType = reader.result.toString().match(/[^:]\w+\/[\w-+\d.]+(?=;|,)/)[0];
      let encoded = reader.result.toString().replace(/^data:(.*,)?/, '');
      this.fileProp.fileAsBase = encoded
      if ((encoded.length % 4) > 0) {
        this.fileProp.fileAsBase += '='.repeat(4 - (encoded.length % 4));
      }
    }

    reader.readAsDataURL(event.target.files[0]);

    this.onUpload();
  }

  getFiles() {
    this.clientFileService.getFileNamesByClientId(this.currClient.clientId)
      .subscribe(item => {
        this.dataTable = item;
        this.filteredDataTable = item;
        this.updatePaginatedData();
      });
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

}
