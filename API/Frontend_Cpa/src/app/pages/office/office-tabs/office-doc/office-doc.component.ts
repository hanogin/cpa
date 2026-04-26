import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MatMenuTrigger } from '@angular/material/menu';
import { MtxDialog } from '@ng-matero/extensions/dialog';
import { MtxGridColumn } from '@ng-matero/extensions/grid';
import { ClientService, ClientFileService } from 'src/app/_core/services';
import { OfficeFileService } from 'src/app/_core/services/my-office/officeFile.service';

@Component({
  selector: 'app-office-doc',
  templateUrl: './office-doc.component.html',
  styleUrls: ['./office-doc.component.scss']
})
export class MyOfficeDocComponent implements OnInit {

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
  clientFilesName: any[]
  clientFilesNameColumn: MtxGridColumn[] = [
    { header: 'מספר', field: 'index', sortable: true, width: '20px' },
    { header: 'שם הקובץ', field: 'fileName', sortable: true },
    { header: 'תאריך יצירה', field: 'createDate', sortable: true },
    { header: 'הערה', field: 'comment', sortable: true, },
    {
      header: 'פעולות',
      field: 'operation',
      width: '160px',
      pinned: 'right',
      right: '0px',
      type: 'button',
      buttons: [
        {
          type: 'icon',
          text: 'download',
          icon: 'download',
          tooltip: 'הורדה',
          click: (rowData) => {
            this.officeFileService.downloadFileById(rowData.officeFileId)
          },
        },
        {
          type: 'icon',
          text: 'delete',
          icon: 'delete',
          tooltip: 'הסרה',
          color: 'warn',
          // disabled: (rowData) => !this.selectedClientModel,
          click: (rowData) => {
            this.mtxDialog.confirm(
              `האם להסיר את הקובץ?`,
              '',
              () => {
                this.officeFileService.deleteFile(rowData.officeFileId)
                  .subscribe(item => {
                    this.getFiles();
                  })
              }
            );
          }
        }
      ]
    }
  ];

  @ViewChild("fileInput", { static: false }) fileInput: ElementRef;
  @ViewChild(MatMenuTrigger) menuTrigger: MatMenuTrigger | undefined;



  constructor(
    private clientService: ClientService,
    private officeFileService: OfficeFileService,
    private mtxDialog: MtxDialog,
    public dialog: MatDialog
  ) {
  }

  ngOnInit(): void {
    this.getFiles();
  }


  // File
  onUpload() {

    let file = {
      fileAsBase: this.fileProp.fileAsBase,
      fileName: this.file.name,
      fileType: this.fileProp.fileType
    };

    this.officeFileService.uploadFile(file)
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
  }

  getFiles() {
    this.officeFileService.getFileNames()
      .subscribe(item => this.clientFilesName = item);
  }
}
