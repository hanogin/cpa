import { Injectable } from '@angular/core';
import { ApiService } from '../_api.service';
import { Observable } from 'rxjs';

import { map } from 'rxjs/operators';
import { UtilService } from '../_util.service';
import { BehaviorSubject } from 'rxjs';
import { HttpParams, HttpResponse } from '@angular/common/http';

@Injectable({
    providedIn: 'root',
})
export class ClientService {

    private clientApi = 'clients/';

    // private currentClient: any;

    private currentClientSubject: BehaviorSubject<any>;
    public cuurentClient: Observable<any>;

    constructor(
        private http: ApiService,
        private utilService: UtilService,
    ) {
        this.currentClientSubject = new BehaviorSubject(null);
        this.cuurentClient = this.currentClientSubject.asObservable();
    }

    public get currentClient(): any {
        return this.currentClientSubject.value;
    }

    get currentClientValue(): any {
        return this.currentClientSubject.getValue();
    }

    getAll(clientType?: any[], searchByGroup2?: string[]): Observable<any[]> {
        let isMikdamot = false;
        let isSalary = false;

        if (searchByGroup2) {
            if (searchByGroup2[0] == 'isMikdamot') {
                isMikdamot = true;
            }

            if (searchByGroup2[0] == 'isSalary') {
                isSalary = true;
            }
        }
        // Remove isSalary from list as in the server it's list of int, and we do not nned it as if isSalry then list should be empty any way
        //   let fixType =  this.utilService.copyObjectToArr(clientType)
        //   fixType = fixType.filter(x => x !== 'isSalary')

        const params = new HttpParams({
            fromObject: { 'list': clientType, isSalary: isSalary, isMikdamot: isMikdamot }
        });

        return this.http.get(this.clientApi, params)
            .pipe(
                map(item => item.map(curr => {
                    // for (var key in curr) {
                    //     if (key.toString().includes('is')) {
                    //         curr[key] = curr[key] ? 'כן' : 'לא'
                    //     }

                    // }

                    // if (curr.insertDate) {
                    //     curr.insertDate = this.utilService.transformDate(curr.insertDate);
                    //     curr.confirmDate = this.utilService.transformDate(curr.confirmDate);
                    //     curr.updateDate = this.utilService.transformDate(curr.updateDate);
                    // }
                    return curr;
                }))
            )
    }

    getAllByFilter(value) {
        return this.http.post(`${this.clientApi}search-filter`, value)
    }

    getAllByClientType(clientType: any[]): Observable<any[]> {
        const params = new HttpParams({
            fromObject: { 'list': clientType }
        });
        return this.http.get(`${this.clientApi}`, params);
    }


    getUserKeyValue(): Observable<any[]> {
        return this.http.get(this.clientApi)
            .pipe(
                map(item => item.map(curr => {
                    curr['value'] = curr.clientId;
                    curr['label'] = curr.name;

                    return curr;
                }))
            )
    }

    getById(id): Observable<any> {
        return this.http.get(`${this.clientApi}${id}`);

        // return this.http.postGeneric(`${this.clientApi}/getById`, val);
    }

    getByIdentityNumBenZug(identityNumBenZug): Observable<any> {
        return this.http.get(`${this.clientApi}identityNumBenZug/${identityNumBenZug}`);
    }

    getByTikMasHachnasaNum(tikMasHachnasaNum): Observable<any> {
        return this.http.get(`${this.clientApi}tikMasHachnasaNum/${tikMasHachnasaNum}`);
    }


    updateClient(client) {
        return this.http.put(`${this.clientApi}personalDetails`, client)
    }
    createClient(client) {
        return this.http.post(`${this.clientApi}personalDetails`, client)
    }

    exportFeesToExcel(months: number, comment: string = ''): Observable<Blob> {
        const encodedComment = encodeURIComponent(comment);
        return this.http.getFile(`${this.clientApi}export-fees?months=${months}&comment=${encodedComment}`)
            .pipe(map((response: any) => response.body));
    }

    exportClientsToExcel(): Observable<Blob> {
        return this.http.getFile(`${this.clientApi}export-clients`)
            .pipe(map((response: any) => response.body));
    }


    initCurrMember(value) {
        this.currentClientSubject.next(value);
    }

    getBanksByClientId() {
        return this.http.get(`${this.clientApi}banks/client/${this.cuurentClient[0].clientId}`,)
    }

    createBank() {

    }

    updateBank() {

    }
}
