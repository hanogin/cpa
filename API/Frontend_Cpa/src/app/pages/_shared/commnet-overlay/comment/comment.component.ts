import { Component, ElementRef, EventEmitter, OnInit, Output, ViewChild } from '@angular/core';
import { CommentsRes } from 'src/app/_core/models';
import { CommentOverlayService, UtilService } from 'src/app/_core/services';
import { environment } from 'src/environments/environment';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { MatFormFieldControl } from '@angular/material/form-field';
import { FileService } from 'src/app/_core/services/file.service';
import { CommentType } from 'src/app/_core/enum';

@Component({
  selector: 'app-comment',
  templateUrl: './comment.component.html',
  styleUrls: ['./comment.component.scss'],
  providers: [{ provide: MatFormFieldControl, useExisting: CommentComponent }]

})
export class CommentComponent implements OnInit {

  public htmlCode: string;
  public htmlDoc: HTMLElement;

  public mentionConfig = {
    items: ['Tom', 'Tim', 'Ted'],
    // mentionSelect: (e: any) => {
    //   return '##' + e.label + '##';
    // },
  };

  // itemSelected(event: any) {
  //   setTimeout(() => {
  //     this.htmlDoc = document.getElementById('my-content');
  //     this.htmlDoc.innerHTML = this.htmlDoc.innerHTML.replace(
  //       '##' + event.label + '##',
  //       ' <b style="background:#f90">' + event.label + '</b>&nbsp;'
  //     );
  //     // put the cursor to the end of field again...
  //     this.selectEnd();
  //   }, 10);
  // }

  // selectEnd() {
  //   let range, selection;
  //   range = document.createRange();
  //   range.selectNodeContents(this.htmlDoc);
  //   range.collapse(false);
  //   selection = window.getSelection();
  //   selection.removeAllRanges();
  //   selection.addRange(range);
  // }

  commentModel: string;
  editorKey = environment.editorKey;

  comments: CommentsRes[];

  selectedFiles: any[] = [];

  uploadedFiles: File[] = [];

  @ViewChild('currentComment') currentComment: ElementRef;

  newChildComment;
  constructor(
    public commentOverlayService: CommentOverlayService,
    public fileService: FileService,
    private sanitizer: DomSanitizer,
    private utilService: UtilService,
  ) {

  }

  ngOnInit(): void {
    this.getAllComment();
    this.commentOverlayService.setCommentReportType(CommentType.Chat)
  }

  async addComent() {
    let files: any = await this.utilService.filesToBase64(this.uploadedFiles)
    files.comment = this.commentModel;

    this.commentOverlayService.addCommentToReportMonth(files)
      .subscribe(item => {
        this.commentModel = null;
        this.getAllComment();
      })
  }

  getAllComment() {
    this.commentOverlayService.getData()
      .subscribe(item => {
        this.comments = item;
        console.log(item)
      })
  }

  showCommentChild(comment) {
    comment.showCommentInput = !comment.showCommentInput;
  }

  postChildComment(clientMontlyReportCommentId: number) {

    this.commentOverlayService.adChildCOmment({ parentId: clientMontlyReportCommentId, comment: this.newChildComment })
      .subscribe(item => {
        this.getAllComment();
        this.newChildComment = '';
      })
  }

  // onFilesSelected(event: any, clientMontlyReportCommentId: number) {
  //   // const inputNode: any = document.querySelector('#file');

  //   const files: FileList = event.target.files;
  //   for (let i = 0; i < files.length; i++) {
  //     let obj = {
  //       currFile: files[i],
  //       clientMontlyReportCommentId: clientMontlyReportCommentId
  //     }
  //     this.selectedFiles.push(obj);
  //   }

  //   if (typeof (FileReader) !== 'undefined') {
  //     const reader = new FileReader();

  //     reader.onload = (e: any) => {
  //     };

  //     // reader.readAsArrayBuffer(inputNode.files[0]);
  //   }
  // }

  removeFile(index: number) {
    this.uploadedFiles.splice(index, 1);
  }

  deleteFileFromComment(fileId) {
    this.commentOverlayService.deleteFileFromComment(fileId)
      .subscribe(item => this.getAllComment())
  }

  onFilesSelected(event: any) {
    this.uploadedFiles = [];

    const files: FileList = event.target.files;
    for (let i = 0; i < files.length; i++) {
      this.uploadedFiles.push(files[i]);
    }
  }

  async onSaveEdit(comment) {
    let obj = {
      files: await this.utilService.filesToBase64(this.uploadedFiles),
      comment: this.currentComment.nativeElement.value,
      clientMontlyReportCommentId: comment.clientMontlyReportCommentId
    }

    this.commentOverlayService.editComment(obj)
      .subscribe(item => {
        this.getAllComment()
      })
  }

  onEditComment(comment) {
    this.uploadedFiles = [];
    this.commentModel = '';

    this.comments.forEach(element => {
      element.isEdit = false;
    });

    comment.isEdit = true;

    setTimeout(() => {
      this.currentComment.nativeElement.value = comment.comment
    }, 10);
  }

  onDisableEdit() {
    this.comments.forEach(element => {
      element.isEdit = false;
    });
  }

  onDeleteComment(clientMontlyReportCommentId: number) {
    this.commentOverlayService.deleteComment(clientMontlyReportCommentId)
      .subscribe(item => {
        this.getAllComment();
      })
  }

  pintToTopComment(comment) {
    this.commentOverlayService.pintToTopComment(comment.clientMontlyReportCommentId)
      .subscribe(item => this.getAllComment())
  }

  unpinToTopComment(comment) {
    this.commentOverlayService.unpinToTopComment(comment.clientMontlyReportCommentId)
      .subscribe(item => this.getAllComment())
  }
}
