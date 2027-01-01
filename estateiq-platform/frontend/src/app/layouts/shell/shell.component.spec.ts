import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { ShellComponent } from './shell.component';

describe('ShellComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ShellComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('opens and closes the responsive navigation', () => {
    const fixture = TestBed.createComponent(ShellComponent);
    fixture.detectChanges();
    const component = fixture.componentInstance;
    const element = fixture.nativeElement as HTMLElement;
    const menuButton = element.querySelector<HTMLButtonElement>('.menu-button');

    expect(component.sidebarOpen()).toBe(false);
    menuButton?.click();
    fixture.detectChanges();
    expect(component.sidebarOpen()).toBe(true);
    expect(element.querySelector('.shell--sidebar-open')).not.toBeNull();

    component.closeSidebar();
    fixture.detectChanges();
    expect(component.sidebarOpen()).toBe(false);
  });
});
