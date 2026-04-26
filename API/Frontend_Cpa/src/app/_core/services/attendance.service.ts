import { Injectable } from '@angular/core';
import { ApiService } from './_api.service';
import { Observable } from 'rxjs';

import { map } from 'rxjs/operators';
import { UtilService } from './_util.service';
import { BehaviorSubject } from 'rxjs';
import { HttpResponse } from '@angular/common/http';
import * as moment from 'moment'

@Injectable({
    providedIn: 'root',
})
export class AttendanceService {

    private attendanceApi = 'attendance';

    constructor(
        private http: ApiService,
        private utilService: UtilService,
    ) {
    }

    getAll(filter: any = null, userId: number): Observable<any[]> {
      const format = 'YYYY-MM-DD';

      let queryString = '';
      if (filter && filter.fromDate && filter.toDate) {
        queryString = `?fromDate=${moment(filter.fromDate).format(format)}&toDate=${moment(filter.toDate).format( format)}&userId=${userId}`;
      }
        return this.http.get(this.attendanceApi + queryString)
    }

    getBySearch(filter: any): Observable<any[]> {
        return this.http.get(this.attendanceApi)
    }

    isActiveAttendence(): Observable<any[]> {
      return this.http.get(`${this.attendanceApi}/isActive`,)
    }

    // Start
    postStart(val){
      return this.http.post(`${this.attendanceApi}`, val)
    }

    // Update end
    putEnd(){
      return this.http.put(`${this.attendanceApi}/end`,)
    }

    delete(id) {
        return this.http.delete(`${this.attendanceApi}/${id}`,)
    }

    exportToExcel(): Observable<any> {
        return this.http.getFile(`${this.attendanceApi}/export`);
    }
}
