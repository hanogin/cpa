import { Component, OnInit } from '@angular/core';
import { ClientCommentRes, CodeTablerRes } from 'src/app/_core/models';
import { CommentOverlayService, CommentService, GlobalService } from 'src/app/_core/services';

@Component({
  selector: 'app-client-comment',
  templateUrl: './client-comment.component.html',
  styleUrls: ['./client-comment.component.scss']
})
export class ClientCommentComponent implements OnInit {

  commentType: CodeTablerRes[] = [];
  comments: ClientCommentRes[] = [];
  selectedCommentType: number | null = null;

  constructor(
    private globalService: GlobalService,
    private commentService: CommentService
  ) { }

  ngOnInit(): void {
    this.getCommentType();
  }

  onCommentTypeClick(comment: CodeTablerRes) {
    this.selectedCommentType = comment.value; // Set the selected comment type
    this.fetchCommentsForType(comment.value); // Fetch comments for the selected comment type
  }


  getCommentType() {
    this.globalService.getTTable("CommentType")
      .subscribe(item => {
        this.commentType = item;
      })
  }

  fetchCommentsForType(commentTypeId: number) {
    // Example of fetching comments from the service based on the comment type ID
    this.commentService.getCommentByClientCommentType(commentTypeId) // Replace with your actual service method
      .subscribe(comments => {
        this.comments = comments; // Store the fetched comments
      });
  }
}
