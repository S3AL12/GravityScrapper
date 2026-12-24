import { createFileRoute } from '@tanstack/react-router';
import GravityScrapper from '@/game/GravityScrapper';
export const Route = createFileRoute('/')({
 head:()=>({meta:[{title:'Gravity Scrapper — Your quiet corner of the cosmos'},{name:'description',content:'A peaceful, playable low-gravity crystal mining adventure. Explore neon asteroid craters, upgrade your little mech and take your time.'},{property:'og:title',content:'Gravity Scrapper'},{property:'og:description',content:'Small mech. Big discoveries. A peaceful asteroid mining game.'},{property:'og:type',content:'website'},{name:'twitter:card',content:'summary_large_image'}]}),
 component:GravityScrapper,
});