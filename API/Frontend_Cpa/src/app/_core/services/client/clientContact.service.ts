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
export class ClientContactService {

    private clientContactsAPI = 'clientContacts/';


    constructor(
        private http: ApiService,
    ) {

    }

    getClientContactByCLientId(clientId) {
        return this.http.get(`${this.clientContactsAPI}client/${clientId}`,)
    }

    getClientContactByCLientKeyValue(clientId: number): Observable<any[]> {

        return this.http.get(`${this.clientContactsAPI}client/${clientId}`,)
            .pipe(
                map(item => item.map(curr => {
                    curr['value'] = curr.clientContactId;
                    curr['label'] = curr.name;

                    return curr;
                }))
            )
    }

    create() {

    }

    update() {

    }

    delete(clientBankId) {
        return this.http.delete(`${this.clientContactsAPI}${clientBankId}`,)
    }
}