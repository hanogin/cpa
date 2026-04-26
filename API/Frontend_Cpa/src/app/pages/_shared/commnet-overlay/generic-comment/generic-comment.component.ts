import { Component, Input, OnInit } from '@angular/core';
import { DomSanitizer } from '@angular/platform-browser';
import { CommentType } from 'src/app/_core/enum';
import { CommentOverlayService, UtilService } from 'src/app/_core/services';
import { FileService } from 'src/app/_core/services/file.service';

@Component({
  selector: 'app-generic-comment',
  templateUrl: './generic-comment.component.html',
  styleUrls: ['./generic-comment.component.scss']
})
export class GenericCommentComponent implements OnInit {

  comments = [];

  @Input() commentType: CommentType;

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

  getAllComment() {
    this.commentOverlayService.getAllCommentBy()
      .subscribe(item => {
        this.comments = item;
        console.log(item)
      })
  }

  addCommentOfType(commentType: CommentType, comment: string) {

  }

  updateCommentOfType(commnetId: number, commentType: CommentType, comment: string) {

  }

  deleteComment(commentId: number) {
    this.commentOverlayService.deleteComment(commentId)
      .subscribe(item => {
        this.getAllComment()
      })
  }
}
