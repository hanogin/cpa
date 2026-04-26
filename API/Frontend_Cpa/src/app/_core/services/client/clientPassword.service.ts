import { Injectable } from '@angular/core';
import { ApiService } from '../_api.service';
import { Observable } from 'rxjs';

import { map } from 'rxjs/operators';
import { UtilService } from '../_util.service';
import { BehaviorSubject } from 'rxjs';
import { HttpResponse } from '@angular/common/http';
import { ClientService } from './client.service';

@Injectable({
    providedIn: 'root',
})
export class ClientPasswordService {

    private clientSoftwarePasswordAPI = 'clientSoftwarePassword/';


    constructor(
        private http: ApiService,
    ) {

    }

    getAll(clientId: number): Observable<any[]> {
        return this.http.get(`${this.clientSoftwarePasswordAPI}${clientId}`,)
    }

    create() {

    }

    update() {

    }

    updateIsActive(clientSoftwarePasswordId: number, isActive: boolean) {
        let obj = { clientSoftwarePasswordId, isActive };
        return this.http.put(`${this.clientSoftwarePasswordAPI}isActive/${clientSoftwarePasswordId}`, obj,)
    }

    delete(clientSoftwarePasswordId: number) {
        return this.http.delete(`${this.clientSoftwarePasswordAPI}${clientSoftwarePasswordId}`,)
    }
}