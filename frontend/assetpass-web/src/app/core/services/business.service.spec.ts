import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { BusinessService } from './business.service';

describe('BusinessService', () => {
  let service: BusinessService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(BusinessService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should fetch clients with pagination and search params', () => {
    service.getClients(1, 10, 'acero').subscribe();

    const req = httpMock.expectOne((r) => r.url === '/api/clients');
    expect(req.request.method).toBe('GET');
    expect(req.request.params.get('page')).toBe('1');
    expect(req.request.params.get('search')).toBe('acero');
    req.flush({ success: true, data: { items: [], totalCount: 0, page: 1, pageSize: 10, totalPages: 0 } });
  });

  it('should patch equipment status', () => {
    service.changeEquipmentStatus('eq-1', 2).subscribe();

    const req = httpMock.expectOne('/api/equipment/eq-1/status');
    expect(req.request.method).toBe('PATCH');
    expect(req.request.body).toEqual({ status: 2 });
    req.flush({ success: true, data: 'ok' });
  });
});
