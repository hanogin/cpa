import { Injectable } from '@angular/core';
import { ApiService } from '../_api.service';
import { Observable } from 'rxjs';

import { map } from 'rxjs/operators';
import { UtilService } from '../_util.service';
import { BehaviorSubject } from 'rxjs';
import { HttpResponse } from '@angular/common/http';
import { ClientService } from '../client/client.service';
import { ROUTE_PATH } from '../../consts';

@Injectable({
    providedIn: 'root',
})
export class OfficeService {

    private route = ROUTE_PATH;

    private officeInfoAPI;
    // private office = 'officeInfo/';


    constructor(
        private http: ApiService,
        private utilService: UtilService,
    ) {
        this.officeInfoAPI = this.route.officeInfo;
    }


    // Client file
    getOfficeInfo(): Observable<any> {
        return this.http.get(`${this.officeInfoAPI}`)
    }

    createOfficeInfo(obj) {
        return this.http.post(`${this.officeInfoAPI}`, obj)
    }

    updateOfficeInfo(obj) {
        return this.http.put(`${this.officeInfoAPI}/${obj.officeId}`, obj)
    }
}