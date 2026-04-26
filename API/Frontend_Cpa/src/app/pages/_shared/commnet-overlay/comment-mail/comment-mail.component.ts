import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import {
  ApiService,
  ClientmonthReportService,
  CommentOverlayService,
} from 'src/app/_core/services';
import * as moment from 'moment';
import { MtxGridColumn } from '@ng-matero/extensions/grid';
import { FileService } from 'src/app/_core/services/file.service';
import { MtxDialog } from '@ng-matero/extensions/dialog';

@Component({
  selector: 'app-comment-mail',
  templateUrl: './comment-mail.component.html',
  styleUrls: ['./comment-mail.component.scss'],
})
export class CommnetMailComponent implements OnInit {

  @ViewChild('fileInput') fileInputRef!: ElementRef;
  files: any[];
  loading = true;
  comment
  file
  formData = new FormData();

  columns: MtxGridColumn[] = [
    { header: 'תאריך', field: 'insertedDateTime', sortable: true },
    { header: 'שם הקובץ', field: 'fileName', sortable: true },
    { header: 'הערה', field: 'comment', sortable: true },
    { header: 'מיועד לשליחה', field: 'isForSend', sortable: true },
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
            this.fileService.getFileById(rowData.fileId)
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
                this.commentOverlayService.deleteGlobalFile(rowData.clientMontlyReportFileId)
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


  ngOnInit(): void {
    this.getFiles();
  }

  constructor(
    private clientmonthReportService: ClientmonthReportService,
    private commentOverlayService: CommentOverlayService,
    private apiService: ApiService,
    private fileService: FileService,
    private mtxDialog: MtxDialog,

  ) { }

  onSubmit() {


    this.formData.append(
      'reportDate',
      this.commentOverlayService.getCLientAndReportDate().reportMonth
    );
    this.formData.append(
      'clientId',
      this.commentOverlayService.getCLientAndReportDate().clientId
    );
    this.formData.append(
      'comment',
      this.comment
    );

    this.commentOverlayService
      .uploadGlobalFileForReportMonth(this.formData)
      .subscribe(
        (progress) => {
          // Handle progress updates here
        },
        (error) => {
          console.error('Upload error:', error);
          // Handle error
        },
        () => {
          // Handle upload completion
          this.getFiles();

          alert('קבצים עלו בהצלחה');
          this.fileInputRef.nativeElement.value = '';
          this.file = null;
          this.comment = '';
        }
      );

  }

  onFileSelected(event) {
    this.formData = new FormData();

    this.file = event.target.files[0];

    const files: File[] = event.target.files;

    for (let i = 0; i < files.length; i++) {
      this.formData.append('files', files[i]);
    }
  }

  resetSelectedFile() {
    this.file = null;
    this.fileInput.nativeElement.value = "";  
    this.formData = new FormData();
  }
    


  getFiles() {
    this.commentOverlayService
      .getFileNamesForCurrentReportMonthAndCLient()
      .subscribe(item => {
        this.files = item;
        this.loading = false;
      })
  }

  downloadFile(fileId) {
    this.fileService.getFileById(fileId)
  }

  setIsForSend(fileId) {
    this.loading = true;
    this.apiService.put(`clientsMonthlyReportComment/file/isForSend/${fileId}`)
      .subscribe(item => {
        this.getFiles()
        this.loading = false;
      })
  }

}
