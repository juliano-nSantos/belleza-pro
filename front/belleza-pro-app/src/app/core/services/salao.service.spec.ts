/* tslint:disable:no-unused-variable */

import { TestBed, async, inject } from '@angular/core/testing';
import { SalaoService } from './salao.service';

describe('Service: Salao', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [SalaoService]
    });
  });

  it('should ...', inject([SalaoService], (service: SalaoService) => {
    expect(service).toBeTruthy();
  }));
});
