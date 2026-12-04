
/* Desktop View: Full-Height Image on Right, Editorial Text on Left */
@media (min-width: 768px) {
  .services {
    flex-direction: row;
    align-items: stretch; /* Stretches both columns to the full 85vh height */
    padding: 0 0 0 8%;    /* Zero top/bottom/right padding so image touches edges */
  }

  .text-sec {
    width: 50%;
    align-items: flex-start; /* Left-aligns elements on desktop */
    text-align: left;
    padding: 60px 20px 60px 0;
  }

  .img-sec {
    width: 50%;
    justify-content: flex-end;
    align-items: flex-end;
  }

  .img-sec img {
    height: 85vh; /* Forces the image to match the full section height */
    max-height: 100%;
    width: auto;
    object-fit: contain;
    object-position: right bottom;
  }