import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, DestroyRef, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { Router, RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { finalize, timeout } from 'rxjs';
import { environment } from '../../../../environments/environment';

@Component({
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
  <div class="public-site">
    <header>
      <a class="brand" routerLink="/" aria-label="SachinCoat home"><span>SC</span><div><b>SachinCoat</b><small>Painting Services</small></div></a>
      <nav><a routerLink="/" [class.active]="page==='home'">Home</a><a routerLink="/about" [class.active]="page==='about'">About</a><a routerLink="/services" [class.active]="page==='services'">Services</a><a routerLink="/projects" [class.active]="page==='projects'">Projects</a><a routerLink="/before-after" [class.active]="page==='before-after'">Before & After</a><a routerLink="/contact" [class.active]="page==='contact'">Contact</a></nav>
      <a class="quote" routerLink="/quotation">Get Free Quote</a>
    </header>

    <main>
      <section class="hero" *ngIf="page==='home'">
        <div class="hero-copy"><span class="eyebrow">A fresh perspective for every room</span><h1>Come home to<br><em>beautiful colour.</em></h1><p>Thoughtful colour, meticulous preparation and a flawless finish—crafted around the way you live.</p><div class="hero-actions"><a routerLink="/booking">Book Painting</a><a class="outline" routerLink="/quotation">Free Quotation</a></div><div class="hero-note"><span>✦</span> Considered craft. Lasting finish. Zero mess.</div></div>
      </section>

      <section class="page-hero" *ngIf="page!=='home'">
        <span>{{eyebrow}}</span><h1>{{title}}</h1><p>{{subtitle}}</p>
      </section>

      <section class="services-section" *ngIf="page==='home'||page==='services'">
        <div class="section-head"><div><span>What we do</span><h2>Painting services</h2></div><a routerLink="/quotation" *ngIf="page==='home'">View quotation options →</a></div>
        <div class="cards"><article *ngFor="let service of services"><div class="paint-icon">◆</div><h3>{{service.serviceName}}</h3><p>{{service.description || 'Professional, durable and beautifully finished.'}}</p><a routerLink="/quotation">Request this service →</a></article><div class="empty" *ngIf="servicesError" role="alert">{{servicesError}} <button type="button" (click)="load()">Retry</button></div><div class="empty" *ngIf="!loading&&!services.length&&!servicesError">Our service catalogue is being updated.</div></div>
      </section>

      <section class="why-section" *ngIf="page==='home'">
        <div class="section-head"><div><span>The SachinCoat difference</span><h2>Care in every coat.</h2></div><p>Professional from first conversation to final walk-through.</p></div>
        <div class="why-grid">
          <article><span>01</span><h3>Prepared with care</h3><p>We protect your home and prepare every surface for a smooth, lasting finish.</p></article>
          <article><span>02</span><h3>Colours with purpose</h3><p>Thoughtful guidance helps you find the right shade, sheen and finish for your space.</p></article>
          <article><span>03</span><h3>Clear from day one</h3><p>Transparent estimates, reliable scheduling and updates you can count on.</p></article>
          <article><span>04</span><h3>Leave it spotless</h3><p>Careful clean-up and a final review make the finished room feel ready to enjoy.</p></article>
        </div>
      </section>

      <section class="before-home" *ngIf="page==='home'">
        <div class="before-home-copy"><span class="eyebrow">A little inspiration</span><h2>See your space<br>in a new light.</h2><p>From tired walls to a beautifully refreshed home, a considered finish changes how a room feels.</p><a routerLink="/before-after">Explore transformations <b>→</b></a></div>
        <div class="before-home-pair"><figure><img src="/assets/images/painter-at-work.jpg" alt="Paint roller applying a fresh coat to an interior wall"><figcaption>Careful painting in progress</figcaption></figure><figure><img src="/assets/images/living-room.jpg" alt="Warm, freshly finished living room"><figcaption>Finished with care</figcaption></figure></div>
      </section>

      <section class="project-section" *ngIf="page==='home'||page==='projects'">
        <div class="section-head"><div><span>Selected work</span><h2>Recent projects</h2></div></div>
        <div class="projects"><article *ngFor="let project of projects"><div class="project-art"><img *ngIf="hasProjectImage(project)" [src]="getProjectImage(project)" [alt]="project.projectName + ' project'" (error)="onProjectImageError(project)"><div *ngIf="!hasProjectImage(project)" class="project-image-placeholder" aria-label="No project image available"><span>SC</span><small>Project photo coming soon</small></div><span>{{project.status}}</span></div><h3>{{project.projectName}}</h3><p>{{project.description || 'A SachinCoat painting project'}}</p></article><div class="empty" *ngIf="projectsError" role="alert">{{projectsError}} <button type="button" (click)="load()">Retry</button></div><div class="empty" *ngIf="!loading&&!projects.length&&!projectsError">New projects will appear here soon.</div></div>
      </section>

      <section class="before-section" *ngIf="page==='before-after'">
        <article *ngFor="let item of beforeAfterProjects">
          <h2>{{item.project.projectName}}</h2>
          <div class="before-after-pair">
            <figure *ngIf="item.before"><img [src]="getMediaUrl(item.before.fileUrl)" [alt]="item.project.projectName + ' before painting'"><figcaption>Before</figcaption></figure>
            <figure *ngIf="item.after"><img [src]="getMediaUrl(item.after.fileUrl)" [alt]="item.project.projectName + ' after painting'"><figcaption>After</figcaption></figure>
          </div>
        </article>
        <p class="empty" *ngIf="!beforeAfterProjects.length">Before and after photos will appear here when projects are published with both image types.</p>
      </section>

      <section class="testimonial-section" *ngIf="page==='home'&&testimonials.length">
        <div class="section-head"><div><span>Kind words from our clients</span><h2>Good work gets noticed.</h2></div></div>
        <div class="testimonial-grid"><article *ngFor="let testimonial of testimonials"><div class="stars" [attr.aria-label]="testimonial.rating + ' out of 5 stars'">{{'★★★★★'.slice(0, testimonial.rating || 5)}}</div><blockquote>“{{testimonial.review}}”</blockquote><strong>{{testimonial.clientName}}</strong><small>Verified SachinCoat client</small></article></div>
      </section>

      <section class="about-section" *ngIf="page==='about'||page==='home'">
        <div class="about-art">SC</div><div><span>About SachinCoat</span><h2>Precision in every brushstroke.</h2><p>We combine premium materials, disciplined site care and clear communication to deliver a finish you can be proud of.</p><ul><li>Detailed surface preparation</li><li>Clean, respectful execution</li><li>Reliable timelines</li></ul></div>
      </section>

      <section class="business-contact" *ngIf="page==='contact'">
        <div>
          <span class="eyebrow">Saved business details</span>
          <h2>{{businessProfile?.businessName || 'Contact our painting team'}}</h2>
          <p *ngIf="businessProfile?.address || businessLocation?.addressLine">
            {{businessLocation?.addressLine || businessProfile?.address}}
            <span *ngIf="businessLocation?.cityName"> · {{businessLocation.cityName}}</span>
          </p>
          <a *ngIf="businessProfile?.phone" [href]="'tel:' + businessProfile.phone">{{businessProfile.phone}}</a>
          <a *ngIf="businessProfile?.whatsApp">WhatsApp: {{businessProfile.whatsApp}}</a>
          <a *ngIf="businessProfile?.email" [href]="'mailto:' + businessProfile.email">{{businessProfile.email}}</a>
          <a class="map-link" *ngIf="mapUrl" [href]="mapUrl" target="_blank" rel="noopener noreferrer">Open saved business location in Google Maps ↗</a>
          <p class="contact-note" *ngIf="!businessProfile && profileError">{{profileError}}</p>
          <p class="contact-note" *ngIf="!businessProfile && !profileError">Business contact details have not been configured yet.</p>
        </div>
      </section>

      <section class="form-section" *ngIf="page==='quotation'||page==='booking'||page==='contact'">
        <div class="form-copy"><span>{{eyebrow}}</span><h2>{{title}}</h2><p>{{subtitle}}</p></div>
        <form (ngSubmit)="submit()">
          <label>Name<input [(ngModel)]="form.name" name="name" required /></label>
          <label>Phone<input [(ngModel)]="form.phone" name="phone" required /></label>
          <label>Email<input [(ngModel)]="form.email" name="email" type="email" /></label>
          <label *ngIf="page==='quotation'||page==='booking'">Service<select [(ngModel)]="form.serviceId" name="serviceId"><option [ngValue]="null">Select a service</option><option *ngFor="let s of services" [ngValue]="s.serviceId">{{s.serviceName}}</option></select></label>
          <label *ngIf="page==='contact'">Subject<input [(ngModel)]="form.subject" name="subject" /></label>
          <label>{{page==='booking'?'Preferred date and project details':'Message'}}<textarea [(ngModel)]="form.message" name="message" rows="5"></textarea></label>
          <button type="submit" [disabled]="submitting">{{submitting?'Sending...':'Send Request'}}</button><p class="success" *ngIf="success">{{success}}</p>
        </form>
      </section>

      <section class="home-contact" *ngIf="page==='home'"><div><span class="eyebrow">Your next chapter starts here</span><h2>Let’s make home feel like yours.</h2><p>Tell us what you’re imagining. We’ll take it from there.</p></div><a routerLink="/contact">Talk to our team <b>→</b></a></section>
    </main>

    <footer><div><b>SachinCoat Painting Services</b><p>Premium painting for homes and businesses.</p></div><div><a routerLink="/booking">Online Booking</a><a routerLink="/quotation">Free Quotation</a><a routerLink="/contact">Contact Us</a></div></footer>
  </div>`,
  styles: [`
  :host{display:block}.public-site{--navy:#10243e;--gold:#b58a46;--cream:#f7f2e7;color:var(--navy);min-height:100vh;background:#fff;font-family:Arial,sans-serif}header{height:82px;display:flex;align-items:center;gap:36px;padding:0 max(24px,calc((100vw - 1180px)/2));border-bottom:1px solid #e9e3d7}.brand{display:flex;align-items:center;gap:10px;text-decoration:none;color:var(--navy);margin-right:auto}.brand>span{display:grid;place-items:center;width:44px;height:44px;border-radius:50%;background:var(--navy);color:#fff;font-weight:800}.brand div{display:flex;flex-direction:column}.brand small{color:#9b7a45}nav{display:flex;gap:22px}nav a{color:var(--navy);text-decoration:none;font-size:.92rem}nav a.active{color:var(--gold);font-weight:700}.quote{background:var(--gold);color:white;text-decoration:none;padding:12px 16px;border-radius:6px;font-weight:700}.hero{min-height:560px;padding:70px max(24px,calc((100vw - 1180px)/2));display:grid;grid-template-columns:1.6fr .7fr;align-items:center;background:linear-gradient(120deg,#f8f4ea 65%,#dce6ef)}.hero h1{font-size:clamp(48px,7vw,78px);line-height:.98;margin:18px 0}.hero h1 em{color:var(--gold);font-family:Georgia}.hero p{max-width:600px;font-size:1.1rem;line-height:1.7}.eyebrow,.page-hero>span,.section-head span,.about-section>div>span,.form-copy>span{color:var(--gold);text-transform:uppercase;letter-spacing:.16em;font-weight:800;font-size:.75rem}.hero-actions{display:flex;gap:12px;margin-top:26px}.hero-actions a{background:var(--navy);color:white;text-decoration:none;padding:15px 22px;border-radius:6px}.hero-actions .outline{background:transparent;color:var(--navy);border:1px solid var(--navy)}.hero-card{background:var(--navy);color:white;width:220px;height:260px;border-radius:120px 120px 14px 14px;justify-self:end;text-align:center;padding-top:75px}.hero-card>span{font-size:56px;color:#dfbd7a}.swatches{display:flex;justify-content:center}.swatches i{width:38px;height:38px;border-radius:50%;border:3px solid white;margin:-4px;background:#b58a46}.swatches i:nth-child(2){background:#d8c09a}.swatches i:nth-child(3){background:#415a75}.page-hero{padding:70px max(24px,calc((100vw - 1180px)/2));background:var(--cream)}.page-hero h1{font-size:52px;margin:10px 0}.services-section,.project-section,.about-section,.before-section{padding:80px max(24px,calc((100vw - 1180px)/2))}.section-head{display:flex;justify-content:space-between;align-items:end;margin-bottom:28px}.section-head h2,.about-section h2{font-size:38px;margin:7px 0}.cards,.projects{display:grid;grid-template-columns:repeat(3,1fr);gap:18px}.cards article,.projects article{border:1px solid #e8e4dc;padding:24px;border-radius:12px}.paint-icon{font-size:28px;color:var(--gold)}.cards article a,.section-head a{color:var(--gold);font-weight:700;text-decoration:none}.project-art{height:210px;border-radius:8px;background:linear-gradient(135deg,#bda36f,#d9d6c9);display:flex;align-items:flex-start;padding:12px}.project-art>span{background:white;padding:6px 9px;border-radius:20px;font-size:.75rem}.project-image-placeholder{width:100%;height:100%;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:8px;color:#fff;background:linear-gradient(135deg,#203b59,#967849)}.project-image-placeholder span{display:grid;place-items:center;width:54px;height:54px;border:1px solid rgba(255,255,255,.55);border-radius:50%;font-weight:800;font-size:1rem}.project-image-placeholder small{color:#f7f2e7}.about-section{display:grid;grid-template-columns:.8fr 1fr;gap:60px;align-items:center;background:#f8f6f1}.about-art{height:360px;display:grid;place-items:center;background:var(--navy);color:#dfbd7a;font-size:70px;border-radius:220px 220px 12px 12px}.about-section ul{line-height:2}    .before-section{display:grid;grid-template-columns:1fr 1fr;gap:22px}.before-section article{padding:20px;background:#f8f6f1;border-radius:12px}.before-section h2{margin-top:0}.before-after-pair{display:grid;grid-template-columns:1fr 1fr;gap:12px}.before-after-pair figure{margin:0}.before-after-pair img{width:100%;height:280px;object-fit:cover;border-radius:8px}.before-after-pair figcaption{padding:7px 0;font-weight:700}.before-section .empty{grid-column:1/-1;text-align:center;padding:30px}.business-contact{padding:50px max(24px,calc((100vw - 1180px)/2));background:#f8f6f1}.business-contact h2{font-size:30px;margin:10px 0}.business-contact a{display:block;color:#173c60;margin:10px 0;text-decoration:none}.business-contact .map-link{color:#956b2d;font-weight:700}.contact-note{color:#687587}.form-section{padding:80px max(24px,calc((100vw - 1180px)/2));display:grid;grid-template-columns:.8fr 1fr;gap:70px;background:var(--cream)}.form-copy h2{font-size:44px}.form-section form{background:white;padding:28px;border-radius:14px}.form-section label{display:block;margin:12px 0;font-weight:700}.form-section input,.form-section select,.form-section textarea{width:100%;box-sizing:border-box;margin-top:6px;padding:12px;border:1px solid #d7d4cc;border-radius:7px}.form-section button{width:100%;border:0;background:var(--navy);color:white;padding:14px;border-radius:7px;font-weight:800}.success{color:#18794e;text-align:center}footer{background:var(--navy);color:white;padding:45px max(24px,calc((100vw - 1180px)/2));display:flex;justify-content:space-between}footer p{color:#bec7d3}footer div:last-child{display:flex;gap:18px}footer a{color:white;text-decoration:none}.empty{grid-column:1/-1;text-align:center;padding:30px}
  .hero{color:#fff;background:linear-gradient(90deg,rgba(13,31,53,.86),rgba(13,31,53,.34)),url('/assets/images/painting-home.jpg') center/cover no-repeat}.hero h1{color:#fff}.hero p,.hero-note{color:#f5f1e9}
  .project-art{position:relative;overflow:hidden;padding:0}.project-art img{width:100%;height:100%;object-fit:cover}.project-art span{position:absolute;top:12px;left:12px}
  @media(max-width:900px){header{height:auto;min-height:76px;flex-wrap:wrap;padding-top:12px;padding-bottom:12px}nav{order:3;width:100%;overflow:auto}.quote{margin-left:auto}.hero{grid-template-columns:1fr}.hero-card{display:none}.cards,.projects{grid-template-columns:1fr 1fr}.about-section,.form-section{grid-template-columns:1fr}.before-section{grid-template-columns:1fr}.hero h1{font-size:48px}}
  @media(max-width:600px){nav{gap:14px}.cards,.projects{grid-template-columns:1fr}.page-hero h1{font-size:38px}.section-head{align-items:start}.about-art{height:260px}footer{flex-direction:column;gap:20px}.hero{min-height:500px}.hero-actions{flex-direction:column}.hero-actions a{text-align:center}}
  `]
})
export class PublicSiteComponent implements OnInit {
  private http=inject(HttpClient); private router=inject(Router);
  private readonly changeDetector=inject(ChangeDetectorRef);
  private readonly destroyRef=inject(DestroyRef);
  page='home'; title=''; eyebrow=''; subtitle=''; loading=true; submitting=false; success='';
  servicesError=''; projectsError='';
  services:any[]=[]; projects:any[]=[];   projectMedia:any[]=[]; testimonials:any[]=[]; projectImageErrors=new Set<number>();
  businessProfile:any|null=null; businessLocation:any|null=null; profileError='';
  form:any={name:'',phone:'',email:'',serviceId:null,subject:'',message:''};
  ngOnInit(){this.router.events.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(()=>this.syncPage());this.syncPage();this.load();}
  syncPage(){
    const path=this.router.url.split('?')[0].replace(/^\//,'');
    this.page=path||'home';
    const copy:any={
      about:['SachinCoat Story','About us','Experience, care and craft in every painting project.'],
      services:['Complete painting solutions','Our Services','Interior, exterior and specialist coating services.'],
      projects:['Project Gallery','Our Projects','A selection of recent residential and commercial work.'],
      'before-after':['The transformation','Before & After','See the difference thoughtful preparation and colour make.'],
      quotation:['Free Project Estimate','Free quotation','Tell us about your project and receive a clear estimate.'],
      booking:['Plan your painting visit','Online booking','Choose a convenient time and our team will confirm the visit.'],
      contact:['We would love to hear from you','Contact us','Speak with our painting team about your next project.']
    };
    const value=copy[this.page]; this.eyebrow=value?.[0]||'Premium painting'; this.title=value?.[1]||''; this.subtitle=value?.[2]||'';
  }
  load(){
    this.loading=true;this.servicesError='';this.projectsError='';
    this.http.get<any[]>(`${environment.apiUrl.replace(/\/+$/, '')}/Service/public`).pipe(timeout(20000)).subscribe({
      next:v=>{this.services=v;this.changeDetector.markForCheck()},
      error:()=>{this.servicesError='Services could not be loaded.';this.changeDetector.markForCheck()}
    });
    this.http.get<any[]>(`${environment.apiUrl.replace(/\/+$/, '')}/Project/public-portfolio`).pipe(timeout(20000),finalize(()=>{this.loading=false;this.changeDetector.markForCheck()})).subscribe({
      next:v=>this.projects=v,
      error:()=>{this.projectsError='Projects could not be loaded.';this.changeDetector.markForCheck()}
    });
    this.http.get<any[]>(`${environment.apiUrl.replace(/\/+$/, '')}/ProjectMedia/public-gallery`).pipe(timeout(20000)).subscribe({
      next:v=>{this.projectMedia=v.filter(m=>m.fileUrl);this.changeDetector.markForCheck()},
      error:()=>this.changeDetector.markForCheck()
    });
    this.http.get<any[]>(`${environment.apiUrl.replace(/\/+$/, '')}/Testimonial/approved`).pipe(timeout(20000)).subscribe({
      next:v=>{this.testimonials=v.filter(t=>t.isActive&&!t.isDeleted);this.changeDetector.markForCheck()},
      error:()=>this.changeDetector.markForCheck()
    });
    this.http.get<any[]>(`${environment.apiUrl.replace(/\/+$/, '')}/BusinessProfile/public`).pipe(timeout(20000)).subscribe({
      next:profiles=>{
        this.businessProfile=profiles
          .filter(profile=>profile.isActive&&!profile.isDeleted)
          .sort((a,b)=>new Date(b.createdAt).getTime()-new Date(a.createdAt).getTime())[0]??null;
        this.changeDetector.markForCheck();
      },
      error:()=>{this.profileError='Saved company contact details are temporarily unavailable.';this.changeDetector.markForCheck()}
    });
  }
  get mapUrl():string|null {
    if(this.businessLocation?.googleMapsUrl)return this.businessLocation.googleMapsUrl;
    if(this.businessLocation?.latitude!=null&&this.businessLocation?.longitude!=null){
      return `https://www.google.com/maps/search/?api=1&query=${encodeURIComponent(`${this.businessLocation.latitude},${this.businessLocation.longitude}`)}`;
    }
    const address=this.businessLocation?.addressLine||this.businessProfile?.address;
    const query=[address,this.businessLocation?.cityName].filter(Boolean).join(', ');
    return query?`https://www.google.com/maps/search/?api=1&query=${encodeURIComponent(query)}`:null;
  }
  get beforeAfterProjects():{project:any;before:any|null;after:any|null}[] {
    return this.projects.map(project=>{
      const media=this.projectMedia.filter(item=>item.projectId===project.projectId);
      return {
        project,
        before:media.find(item=>String(item.mediaType||'').toLowerCase()==='before')??null,
        after:media.find(item=>String(item.mediaType||'').toLowerCase()==='after')??null
      };
    }).filter(item=>item.before||item.after);
  }
  getMediaUrl(fileUrl:string):string {
    if(/^https?:\/\//i.test(fileUrl))return fileUrl;
    return `${environment.apiUrl.replace(/\/api\/?$/i,'')}/${fileUrl.replace(/^\/+/, '')}`;
  }
  getProjectImage(project:any):string|null {
    const url=project.imageUrl || this.projectMedia.find(media=>media.projectId===project.projectId)?.fileUrl;
    if(!url) return null;
    return this.getMediaUrl(url);
  }
  hasProjectImage(project:any):boolean {
    return !!this.getProjectImage(project)&&!this.projectImageErrors.has(project.projectId);
  }
  onProjectImageError(project:any):void {
    this.projectImageErrors.add(project.projectId);
    this.changeDetector.markForCheck();
  }
  submit(){
    if(!this.form.name.trim()||!this.form.phone.trim()){alert('Name and phone are required.');return;}
    this.submitting=true;this.success='';
    if(this.page==='contact'){
      const body={name:this.form.name,phone:this.form.phone,email:this.form.email||null,subject:this.form.subject,message:this.form.message||'General website enquiry'};
      this.http.post(`${environment.apiUrl.replace(/\/+$/, '')}/Contact`,body).subscribe({next:()=>this.done('Thank you. We will contact you shortly.'),error:e=>this.fail(e)});
    }else{
      const prefix=this.page==='booking'?'[Booking]':'[Quotation]';
      const body={clientId:null,serviceId:this.form.serviceId,locationId:null,name:this.form.name,phone:this.form.phone,email:this.form.email||null,message:`${prefix} ${this.form.message||''}`};
      this.http.post(`${environment.apiUrl.replace(/\/+$/, '')}/Enquiry`,body).subscribe({next:()=>this.done(this.page==='booking'?'Your booking request was submitted.':'Your quotation request was submitted.'),error:e=>this.fail(e)});
    }
  }
  done(message:string){this.submitting=false;this.success=message;this.form={name:'',phone:'',email:'',serviceId:null,subject:'',message:''};this.changeDetector.markForCheck();}
  fail(e:any){this.submitting=false;alert(e.error?.message||'Unable to submit your request.');this.changeDetector.markForCheck();}
}
