import { TestBed } from '@angular/core/testing';

import { LabAnalytics } from './lab-analytics';

describe('LabAnalytics', () => {
  let service: LabAnalytics;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(LabAnalytics);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
