import { Injectable } from '@angular/core';
import { ApiService } from './_api.service';
import { Observable } from 'rxjs';

import { map } from 'rxjs/operators';
import { UtilService } from './_util.service';
import { BehaviorSubject } from 'rxjs';
import { HttpResponse } from '@angular/common/http';
import * as moment from 'moment';
import { CommentGeneralData, CommentsRes } from '../models';
import { CommentType } from '../enum';

@Injectable({
  providedIn: 'root',
})
export class CommentOverlayService {
  private commentGeneralData: CommentGeneralData;
  private currentcommentTypeId: CommentType;

  private reportMonthCommentAPI = 'clientsMonthlyReportComment';
  private clientsMonthlyReportAPI = 'clientsMonthlyReport/';

  constructor(private http: ApiService, private utilService: UtilService) { }

  // General data of comment service
  setClientAndReportDate(commentGeneralData: CommentGeneralData) {
    this.commentGeneralData =
      this.utilService.copyObjectToObject(commentGeneralData);
    this.commentGeneralData.reportMonth = moment(
      commentGeneralData.reportMonth
    ).format('YYYY-MM-DD');
  }

  getCLientAndReportDate() {
    let obj = {
      clientId: this.commentGeneralData.clientId,
      reportMonth: this.commentGeneralData.reportMonth,
    };

    return obj;
  }

  setCommentReportType(commentType: CommentType) {
    this.currentcommentTypeId = commentType;
  }

  getData(): Observable<CommentsRes[]> {
    let obj = {
      clientId: this.commentGeneralData.clientId,
      reportMonth: this.commentGeneralData.reportMonth,
    };

    return this.http.get(
      `${this.reportMonthCommentAPI}?reportMonth=${obj.reportMonth}&clientId=${obj.clientId}`
    );
  }
  
  getAllCommentBy(){
    let obj = {
      clientId: this.commentGeneralData.clientId,
      reportMonth: this.commentGeneralData.reportMonth,
    };

  return this.http.get(  `${this.reportMonthCommentAPI}/commentType/?reportMonth=${obj.reportMonth}&clientId=${obj.clientId}`);

  }

  // Http

  getCommentAnFileNamesForReportMonth() {
    this.http.get(`${this.reportMonthCommentAPI}`);
  }

  addCommentToReportMonth(files): Observable<any> {
    let obj = {
      comment: files.comment,
      reportDate: this.commentGeneralData.reportMonth,
      clientId: this.commentGeneralData.clientId,
      files: files,
      commentTypeId: this.currentcommentTypeId,
    };

    return this.http.post(`${this.reportMonthCommentAPI}`, obj);
  }

  adChildCOmment(childCommentObj) {
    let obj = {
      comment: childCommentObj.comment,
      reportDate: this.commentGeneralData.reportMonth,
      clientId: this.commentGeneralData.clientId,
      parentId: childCommentObj.parentId,
      commentTypeId: this.currentcommentTypeId,
      files: null
    };

    return this.http.post(`${this.reportMonthCommentAPI}/child`, obj);
  }

  editComment(obj) {
    return this.http.put(
      `${this.reportMonthCommentAPI}/${obj.clientMontlyReportCommentId}`,
      obj
    );
  }

  deleteComment(clientMontlyReportCommentId: number) {
    return this.http.delete(
      `${this.reportMonthCommentAPI}/${clientMontlyReportCommentId}`
    );
  }

  pintToTopComment(clientMontlyReportCommentId: number) {
    return this.http.put(
      `${this.reportMonthCommentAPI}/pinToTop/${clientMontlyReportCommentId}`
    );
  }

  unpinToTopComment(clientMontlyReportCommentId: number) {
    return this.http.put(
      `${this.reportMonthCommentAPI}/unpinToTop/${clientMontlyReportCommentId}`
    );
  }

  deleteFileFromComment(fileId: number) {
    return this.http.delete(
      `${this.reportMonthCommentAPI}/file/${fileId}`
    );
  }

  deleteGlobalFile(clientMontlyReportFileId) {
    return this.http.delete(
      `${this.reportMonthCommentAPI}/globalFileUpload/${clientMontlyReportFileId}`
    );
  }
  addFileToReportMonth() { }

  removeFileToReportMonth(fileId: number) { }



  uploadGlobalFileForReportMonth(eventData: FormData) {
    return this.http.postFile(
      `${this.reportMonthCommentAPI}/globalFileUpload`,
      eventData
    );
  }

  getFileNamesForCurrentReportMonthAndCLient() {
    let obj = {
      clientId: this.commentGeneralData.clientId,
      reportMonth: this.commentGeneralData.reportMonth,
    };
    return this.http.get(
      `${this.reportMonthCommentAPI}/globalFileUpload?reportMonth=${obj.reportMonth}&clientId=${obj.clientId}`
    );
  }
}
