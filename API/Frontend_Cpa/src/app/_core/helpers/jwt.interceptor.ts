import { Injectable } from '@angular/core';
import {
  HttpRequest,
  HttpHandler,
  HttpEvent,
  HttpInterceptor,
  HttpContextToken,
  HttpResponse,
} from '@angular/common/http';
import {
  AuthenticationService,
  LoadingService,
  NotificationService,
  UtilService,
} from '../services';
import { Observable } from 'rxjs';
import { catchError, map } from 'rxjs/operators';

export const BYPASS_LOG = new HttpContextToken<boolean>(() => false);
export const IsAvoidAppJsonHeader = new HttpContextToken<boolean>(() => false);

@Injectable()
export class JwtInterceptor implements HttpInterceptor {
  constructor(
    private authenticationService: AuthenticationService,
    private utilService: UtilService,
    private _loading: LoadingService,
    private _notificationService: NotificationService
  ) { }

  intercept(
    request: HttpRequest<any>,
    next: HttpHandler
  ): Observable<HttpEvent<any>> {
    // add auth header with jwt if user is logged in and request is to the api url
    const currentUser = this.authenticationService.currentUserValue;
    const isLoggedIn = currentUser && currentUser.token;

    let headersConfig = {};

    if (this.ignoreDefaultJasonHeader(request)) {
    } else {
      headersConfig = {
        'Content-Type': 'application/json',
        Accept: 'application/json',
      };
    }

    // Example only
    if (request.context.get(BYPASS_LOG) === true) {
      const req = request.clone();
      return next.handle(req);
    }

    if (request.url.includes('hebcal')) {
      const req = request.clone();
      return next.handle(req);
    }

    // Fix date object
    if (request.method !== 'GET') {
      for (const key in request.body) {
        if (request.body[key] instanceof Date) {
          request.body[key] = this.utilService.formatDatetime(request.body[key]);
        }
      }
    }

    if (isLoggedIn) {
      headersConfig['Authorization'] = `Bearer ${currentUser.token}`;
    }

    const req = request.clone({
      setHeaders: headersConfig,
      withCredentials: true,
    });

    // if url contain 'asset' then do not set loading
    if (!request.url.includes('assets')) {
      this._loading.setLoading(true, request.url);
    }

    return next
      .handle(req)
      .pipe(
        catchError((err) => {
          this._loading.setLoading(false, request.url);
          return err;
        })
      )
      .pipe(
        map<HttpEvent<any>, any>((evt: HttpEvent<any>) => {
          if (evt instanceof HttpResponse) {
            this._loading.setLoading(false, request.url);
            if (['PUT', 'POST'].includes(request.method)) {
              this._notificationService.openSnackBar('פעולה בוצעה בהצלחה');
            }
          }
          return evt;
        })
      );
  }

  private ignoreDefaultJasonHeader(request: HttpRequest<any>) {
    return request.context.get(IsAvoidAppJsonHeader);
  }
}
