import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { map } from 'rxjs/operators';
import { BehaviorSubject } from 'rxjs';
import { HttpResponse } from '@angular/common/http';
import { ApiService } from '../_api.service';

@Injectable({
    providedIn: 'root',
})
export class OfficeInfoService {

    private officeInfoAPI = 'officeInfo/';


    constructor(
        private http: ApiService,
    ) {

    }

    getAll() {
        return this.http.get(`${this.officeInfoAPI}`,)
    }

    create() {

    }

    update(val) {
        return this.http.put(`${this.officeInfoAPI}`, val)
    }
}