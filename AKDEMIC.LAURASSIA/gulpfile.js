/// <binding AfterBuild="" BeforeBuild="" Clean="all" ProjectOpened="" />

const del = require("del"),
    gulp = require("gulp"),
    cleanCSS = require("gulp-clean-css"),
    concat = require("gulp-concat"),
    less = require("gulp-less"),
    rename = require("gulp-rename"),
    replace = require("gulp-replace"),
    terser = require("gulp-terser");
//var strip = require('gulp-strip-comments');

//const config = { quality: 70, progressive: true, compressionLevel: 6, withMetadata: false };

const options = {
    gulpSrc: {
        allowEmpty: true
    },
    rename: {
        suffix: ".min"
    },
    responsive: {
        compressionLevel: 6,
        progressive: true,
        quality: 70,
        withMetadata: false
    }
};

gulp.task("bundle:css", function () {
    return gulp.src([
        `wwwroot/assets/css/vendors.bundle.css`,
        `wwwroot/assets/css/style.bundle.css`,
        `wwwroot/assets/plugins/datatables/**.css`,
        `wwwroot/css/custom**.css`,
        `!wwwroot/assets/css/**.bundle.min.css`,
        `!wwwroot/assets/plugins/*/**.min.css`,
        `!wwwroot/css/custom**.min.css`
    ], options.gulpSrc)
        .pipe(concat({
            path: "bundle.css"
        }))
        .pipe(replace("fonts/", "../assets/css/fonts/"))
        .pipe(gulp.dest(`wwwroot/css`));
});

gulp.task("bundle:js", function () {
    return gulp.src([
        `wwwroot/assets/js/vendors.bundle.js`,
        `wwwroot/assets/js/scripts.bundle.js`,
        `wwwroot/assets/plugins/datatables/**.js`,
        `wwwroot/js/custom**.js`,
        `!wwwroot/assets/js/**.bundle.min.js`,
        `!wwwroot/assets/plugins/*/**.min.js`,
        `!wwwroot/js/custom**.min.js`
    ], options.gulpSrc)
        .pipe(concat({
            path: "bundle.js"
        }))
        .pipe(gulp.dest(`wwwroot/js`));
});

gulp.task("bundle:css:clean", function () {
    return gulp.src([
        `wwwroot/assets/css/vendors.clean.bundle.css`,
        `wwwroot/assets/css/style.clean.bundle.css`,
        `wwwroot/assets/plugins/datatables/**.css`,
        `wwwroot/css/custom**.css`,
        `!wwwroot/assets/css/**.clean.bundle.min.css`,
        `!wwwroot/assets/plugins/*/**.min.css`,
        `!wwwroot/css/custom**.min.css`
    ], options.gulpSrc)
        .pipe(concat({
            path: "bundle.clean.css"
        }))
        .pipe(replace("fonts/", "../assets/css/fonts/"))
        .pipe(gulp.dest(`wwwroot/css`));
});

gulp.task("bundle:js:clean", function () {
    return gulp.src([
        `wwwroot/assets/js/vendors.clean.bundle.js`,
        `wwwroot/assets/js/scripts.clean.bundle.js`,
        `wwwroot/assets/plugins/datatables/**.js`,
        `wwwroot/js/custom**.js`,
        `!wwwroot/assets/js/**.clean.bundle.min.js`,
        `!wwwroot/assets/plugins/*/**.min.js`,
        `!wwwroot/js/custom**.min.js`
    ], options.gulpSrc)
        .pipe(concat({
            path: "bundle.clean.js"
        }))
        .pipe(gulp.dest(`wwwroot/js`));
});

gulp.task("bundle:css:slim", function () {
    return gulp.src([
        `wwwroot/assets/css/vendors.slim.bundle.css`,
        `wwwroot/assets/css/style.slim.bundle.css`,
        `wwwroot/assets/plugins/datatables/**.css`,
        `wwwroot/css/custom**.css`,
        `!wwwroot/assets/css/**.slim.bundle.min.css`,
        `!wwwroot/assets/plugins/*/**.min.css`,
        `!wwwroot/css/custom**.min.css`
    ], options.gulpSrc)
        .pipe(concat({
            path: "bundle.slim.css"
        }))
        .pipe(replace("fonts/", "../assets/css/fonts/"))
        .pipe(gulp.dest(`wwwroot/css`));
});

gulp.task("bundle:js:slim", function () {
    return gulp.src([
        `wwwroot/assets/js/vendors.slim.bundle.js`,
        `wwwroot/assets/js/scripts.slim.bundle.js`,
        `wwwroot/assets/plugins/datatables/**.js`,
        `wwwroot/js/custom**.js`,
        `!wwwroot/assets/js/**.slim.bundle.min.js`,
        `!wwwroot/assets/plugins/*/**.min.js`,
        `!wwwroot/js/custom**.min.js`
    ], options.gulpSrc)
        .pipe(concat({
            path: "bundle.slim.js"
        }))
        .pipe(gulp.dest(`wwwroot/js`));
});

gulp.task("clean:css", async function () {
    return await del([
        `wwwroot/css/themes/**/*.css`,
        `wwwroot/css/bundle**.css`,
        `!wwwroot/css/themes/shared.css`
    ]);
});

gulp.task("clean:js", async function () {
    return await del([
        `wwwroot/js/themes/**/*.js`,
        `wwwroot/js/bundle**.js`,
        `!wwwroot/css/themes/shared.css`
    ]);
});

gulp.task("clean:css:min", async function () {
    return await del([
        `wwwroot/css/areas/**/*.min.css`,
        `wwwroot/css/themes/**/*.min.css`,
        `wwwroot/css/views/**/*.min.css`,
        `wwwroot/css/*.min.css`,
        `!wwwroot/css/themes/shared.css`
    ]);
});

gulp.task("clean:js:min", async function () {
    return await del([
        `wwwroot/js/areas/**/*.min.js`,
        `wwwroot/js/themes/**/*.min.js`,
        `wwwroot/js/views/**/*.min.js`,
        `wwwroot/js/*.min.js`
    ]);
});

gulp.task("compile:less", function () {
    return gulp.src([
        `wwwroot/css/themes/*/**.less`,
        `!wwwroot/css/themes/*/**/colors.less`
    ], options.gulpSrc)
        .pipe(less())
        .pipe(gulp.dest(`wwwroot/css/themes`));
});

gulp.task("min:css", function () {
    return gulp.src([
        `wwwroot/css/**/*.css`,
        `!wwwroot/css/**/*.min.css`,
        `!wwwroot/css/lib/**/*.css`,
        `!wwwroot/css/modules/**/*.css`
    ], options.gulpSrc)
        .pipe(cleanCSS())
        .pipe(rename(options.rename))
        .pipe(gulp.dest(`wwwroot/css`));
});

gulp.task("min:js", async function () {
    return gulp.src([
        `wwwroot/js/**/*.js`,
        `!wwwroot/js/**/*.min.js`,
        `!wwwroot/js/lib/**/*.js`,
        `!wwwroot/js/modules/**/*.js`
    ], options.gulpSrc)
        .pipe(rename(options.rename))
        .pipe(terser())
        .pipe(gulp.dest(`wwwroot/js`));
});

gulp.task("watch:less", async function () {
    return gulp.watch([`wwwroot/css/themes/*/**.less`], "all");
});

gulp.task('images', function () {
    return gulp.src(['./wwwroot/images/themes/**/logo.png']).pipe(responsive({ '**/logo.png': { height: 50, rename: { suffix: "-report" } } }, config)).pipe(gulp.dest('wwwroot/images/themes'));
});

gulp.task("bundle", gulp.parallel(["bundle:css:slim", "bundle:css:clean", "bundle:css", "bundle:js:slim", "bundle:js:clean", "bundle:js"]));
gulp.task("clean", gulp.parallel(["clean:css:min", "clean:css", "clean:js:min", "clean:js"]));
gulp.task("compile", gulp.parallel(["compile:less"]));
gulp.task("min", gulp.parallel(["min:css", "min:js"]));
gulp.task("watch", gulp.parallel(["watch:less"]));
gulp.task("all", gulp.series(["clean", "bundle", "compile", "min"]));

gulp.task('main-script', function () {
    return gulp.src([
        'wwwroot/assets/vendors/jquery/jquery.min.js',
        'wwwroot/assets/vendors/sweetalert/sweetalert.min.js',
        'wwwroot/assets/vendors/moment/min/moment.min.js',
        'wwwroot/lib/perfect-scrollbar/js/perfect-scrollbar.jquery.js',
        'wwwroot/lib/@aspnet/signalr/dist/browser/signalr.min.js',
        'wwwroot/assets/vendors/toastr/toastr.min.js',
        'wwwroot/js/shared.js',
        'wwwroot/lib/angular1.8.2/angular.min.js',
        'wwwroot/lib/angular1.8.2/angular-messages.min.js',
        'wwwroot/lib/angular1.8.2/angular-sanitize.min.js',
        'wwwroot/lib/angular1.8.2/angular-animate.min.js',
        'wwwroot/lib/moment/moment.min.js',
        'wwwroot/lib/moment/moment-with-locales.min.js',
        //'wwwroot/app/app.js',
        'wwwroot/assets/vendors/datatables/media/js/jquery.dataTables.min.js',
        'wwwroot/assets/vendors/datatables/media/js/dataTables.bootstrap4.min.js',
        'wwwroot/assets/vendors/datatables-fixedcolumns/js/dataTables.fixedColumns.js',
        'wwwroot/assets/vendors/datatables-responsive/js/dataTables.responsive.js',
        'wwwroot/js/dataTables.rowGroup.js',
        'wwwroot/assets/vendors/tether/dist/js/tether.min.js',
        'wwwroot/assets/vendors/bootstrap/dist/js/bootstrap.min.js',
        'wwwroot/assets/common/js/common.js',
        'wwwroot/js/shared/shared-functions.js',
        //'wwwroot/lib/quick-nav/quick-nav.min.js',
        'wwwroot/assets/common/js/dropify/js/dropify.js',
        'wwwroot/js/views/calendar/calendar-api.js'
    ], options.gulpSrc)
        .pipe(concat('bundle.js'))
        //.pipe(strip())
        //.pipe(uglify())
        .pipe(rename({ suffix: '.min' }))
        .pipe(gulp.dest('wwwroot/js'));
});
gulp.task('main-css', function () {
    return gulp.src([
        'wwwroot/assets/vendors/bootstrap/dist/css/bootstrap.min.css',
        'wwwroot/assets/common/css/source/helpers/fonts.css',
        'wwwroot/assets/common/css/source/helpers/typography.css',
        'wwwroot/assets/common/css/source/helpers/base.default.css',
        'wwwroot/assets/common/css/source/helpers/base.responsive.css',
        'wwwroot/assets/common/css/source/themes/theme-dark.css',
        'wwwroot/assets/common/css/source/forms/basic-form-elements.css',
        'wwwroot/assets/common/css/source/forms/buttons.css',
        'wwwroot/assets/common/css/source/components/utilities.css',
        'wwwroot/assets/vendors/sweetalert/sweetalert.css',
        //'wwwroot/assets/common/css/source/main.css',
        'wwwroot/css/loading.css',
        //'wwwroot/assets/vendors/webTour/pageguide.min.css',
        'wwwroot/lib/perfect-scrollbar/css/perfect-scrollbar.css',
        //'wwwroot/assets/vendors/datatables/media/css/datatables.min.css',
        'wwwroot/assets/vendors/datatables/media/css/dataTables.bootstrap4.min.css',
        'wwwroot/lib/quick-nav/quick-nav.css',
        'wwwroot/assets/common/js/dropify/css/dropify.min.css',
        'wwwroot/css/views/shared/sidebar-course.css',
        'wwwroot/css/themes/shared.css'
    ], options.gulpSrc)
        .pipe(concat('bundle.css'))
        .pipe(cleanCSS())
        .pipe(rename({ suffix: '.min' }))
        .pipe(gulp.dest('wwwroot/css'));
});

//npm i gulp-less@4.0.1
//npm i gulp-rename
//npm i gulp-sourcemaps@2.6.5
//npm i del@6.0.0
//npm i acorn@8.0.4
//npm i gulp-clean-css
//npm i gulp-concat
//npm i gulp-replace@1.0.0
//npm i gulp-terser@1.4.0
//npm i gulp-strip-comments