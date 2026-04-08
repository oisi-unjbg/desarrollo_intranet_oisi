using AKDEMIC.JOBEXCHANGE.Helpers;
using AKDEMIC.JOBEXCHANGE.ViewModels.ForumViewModels;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using Microsoft.Extensions.Options;
using DocumentFormat.OpenXml.Office2010.Excel;

namespace AKDEMIC.JOBEXCHANGE.Controllers
{
    [Authorize]
    [Route("foro")]
    public class ForumController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IStudentService _studentService;
        private readonly IForumService _forumService;
        private readonly ITopicService _topicService;
        private readonly IPostService _postService;

        public ForumController(
            IStudentService studentService,
            IForumService forumService,
            ITopicService topicService,
            IPostService postService,
            UserManager<ApplicationUser> userManager,
            IOptions<CloudStorageCredentials> storageCredentials,
            ICloudStorageService cloudStorageService
        ) : base(userManager, cloudStorageService)
        {
            _studentService = studentService;
            _forumService = forumService;
            _topicService = topicService;
            _postService = postService;
            _storageCredentials = storageCredentials;
        }

        /// <summary>
        /// Obtiene la vista inicial del foro
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("obtener-foros")]
        public async Task<IActionResult> _ForumsPartialView(string search = null)
        {
            var system = ConstantHelpers.Solution.JobExchange;
            var userId = _userManager.GetUserId(User);
            var result = await _forumService.IndexForumJobExchange(userId, system, search);

            var model = result
                .Select(x => new ForumViewModel
                {
                    Id = x.Id,
                    Description = x.Description,
                    Name = x.Name
                })
                .ToList();

            return PartialView("Partials/_ForumsPartialView", model);
        }

        /// <summary>
        /// Obtiene la vista de categoria del foro
        /// </summary>
        /// <param name="id">Identificador del foro</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("categoria/{id}")]
        public async Task<IActionResult> Category(Guid id)
        {
            var category = await _forumService.Get(id);
            if (category == null)
                return RedirectToAction("Index");

            ViewBag.CategoryId = category.Id;
            ViewBag.CategoryName = category.Name;
            return View();
        }

        [HttpGet("{id}/obtener-topicos")]
        public async Task<IActionResult> _TopicsPartialView(Guid id, string search = null)
        {
            var forum = await _forumService.Get(id);
            if (forum == null)
                return BadRequest("Sucedio un error");

            var topics = await _topicService.GetCustomAllWithIncludesByForum(id, search);

            var model = topics
                .Select(x => new CategoryViewModel
                {
                    TopicId = x.Id,
                    ForumId = x.ForumId,
                    FullName = x.User.FullName,
                    CreatedAt = x.CreatedAt == null ? "-" : x.CreatedAt.ToLocalDateFormat(),
                    Title = x.Title,
                    PostCount = x.Posts.Count()
                })
                .ToList();

            return PartialView("Partials/_TopicsPartialView", model);
        }

        /// <summary>
        /// Guarda un post
        /// </summary>
        /// <param name="post">Objeto que contiene el post</param>
        /// <returns></returns>
        [Route("FillPost")]
        public async Task FillPost(Post post)
        {
            while (post.PostCitedId != null)
            {
                post.PostCited = await _postService.GetPostByPostCitedId(post.PostCitedId.Value);
                await FillPost(post.PostCited);
                return;
            }
            return;
        }

        /// <summary>
        /// Obtiene la vista del topic y del foro
        /// </summary>
        /// <param name="categoryId">Identificador de Foro</param>
        /// <param name="topicId">Identificador del Topic</param>
        /// <returns>Retorna una vista</returns>
        [Route("tema/{categoryid}/{topicid}")]
        public async Task<IActionResult> Topic(Guid categoryId, Guid topicId)
        {
            var user = await _userManager.GetUserAsync(User); ;
            var topicViewModel = new TopicViewModel
            {
                TopicId = topicId,
                CurrentUserId = user.Id,
                CurrentUser = user
            };
            var posts = await _postService.GetPostsByTopicIdAndForumIdNotDeleted(topicId, categoryId);

            foreach (var post in posts)
            {
                await FillPost(post);
            }

            topicViewModel.Posts = posts.ToList();
            var category = await _forumService.Get(categoryId);
            ViewBag.CanUpload = category.CanUploadFile;
            ViewBag.CategoryId = category.Id;
            ViewBag.CategoryName = category.Name;
            var topic = await _topicService.Get(topicId);
            ViewBag.TopicId = topic.Id;
            ViewBag.TopicTitle = topic.Title;
            return View(topicViewModel);
        }

        /// <summary>
        /// Obtiene la vista del topic del foro
        /// </summary>
        /// <returns></returns>
        [HttpGet("categoria/{category}/{topic}")]
        public IActionResult Topic() => View();

        /// <summary>
        /// Crea un nuevo topic
        /// </summary>
        /// <param name="viewModel"></param>
        /// <returns></returns>
        [HttpPost("crear-topic")]
        public async Task<IActionResult> CreateTopic(TopicAddViewModel viewModel)
        {

            string path = "";
            string fileName = "";
            if (viewModel.File != null)
            {
                if (viewModel.File.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC * 2 / 20)
                {
                    return BadRequest($"El tamaño del archivo '{viewModel.File.FileName}' excede el límite de 2MB");
                }

                if (!viewModel.File.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.GENERIC))
                {
                    return BadRequest($"El contenido del archivo '{viewModel.File.FileName}' es inválido");
                }
                string extension = Path.GetExtension(viewModel.File.FileName);
                fileName = Path.GetFileName(viewModel.File.FileName);
                string filename = $"{Guid.NewGuid().ToString()}{extension}";
                path = await _cloudStorageService.UploadFile(viewModel.File.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.FORUM_FILES, filename, extension, ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            }
            var userId = _userManager.GetUserId(User);
            var post = new Post
            {
                Topic = new Topic
                {
                    ForumId = viewModel.ForumId,
                    Title = viewModel.Title,
                    UserId = userId
                },
                Message = viewModel.Message ?? "-",
                PathFile = path,
                FileName = fileName,
                UserId = userId,
                Level = 1
            };
            await _postService.Insert(post);
            return RedirectToAction("Topic", new { categoryId = viewModel.ForumId, topicId = post.Topic.Id });

        }

        /// <summary>
        /// Elimina el topic
        /// </summary>
        /// <param name="topicId">Identificador del topic</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpPost("delete-topic")]
        public async Task<IActionResult> DeleteTopic(Guid topicId)
        {
            var topic = await _topicService.Get(topicId);
            await _topicService.Delete(topic);
            return Ok();
        }

        /// <summary>
        /// Agrega un nuevo post
        /// </summary>
        /// <param name="postViewModel">Modelo del post</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpPost("crear-post/post")]
        public async Task<IActionResult> CreatePost(PostViewModel postViewModel)
        {
            string path = "";
            string fileName = "";
            if (postViewModel.File != null)
            {
                if (postViewModel.File.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 10)
                {
                    return BadRequest($"El tamaño del archivo excede el límite de 2MB");
                }


                string extension = Path.GetExtension(postViewModel.File.FileName);
                fileName = Path.GetFileNameWithoutExtension(postViewModel.File.FileName);
                path = await _cloudStorageService.UploadFile(postViewModel.File.OpenReadStream(),
                                                                              ConstantHelpers.CONTAINER_NAMES.FORUM_FILES,
                                                                               fileName, extension, ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            }

            var userId = _userManager.GetUserId(User);
            var postCited = new Post();
            if (postViewModel.PostCitedId.HasValue)
            {
                postCited = await _postService.Get(postViewModel.PostCitedId.Value);
            }
            else
            {
                int level = 0;
                postCited = await _postService.GetByTopicAndLevel(postViewModel.TopicId, level);
            }
            var topic = await _topicService.Get(postViewModel.TopicId);

            var post = new Post
            {
                Topic = topic,
                PathFile = path,
                FileName = fileName,
                PostCited = postCited,
                Message = postViewModel.Message ?? "--",
                UserId = userId,
                Level = postCited == null ? 1 : 2
            };
            await _postService.Insert(post);
            //return RedirectToAction("Topic", new { categoryId = topic.ForumId,  });
            //return Ok(new {
            //    categoryId = topic.ForumId,
            //    topicId = topic.Id
            //});
            return Ok();

        }

        //Fix this many to one
        [HttpPost("post/eliminar/post")]
        public async Task<IActionResult> DeletePost(Guid id)
        {

            var post = await _postService.GetWithIncludes(id);

            var firstPostForCategory = await _postService.GetWithIncludesByTopic(post.TopicId);


            if (post == firstPostForCategory)
            {
                var topic = await _topicService.Get(post.TopicId);
                await _topicService.Delete(topic);
                await _postService.Delete(post);

                return Ok("Se eliminó el tema correctamente");
            }
            else
            {
                await _postService.Delete(post);
                return Ok();
            }

        }

        #region Descargar PDF

        [HttpGet("descargar/{postId}")]
        public async Task DownloadFile(Guid postId)
        {
            var post = await _postService.Get(postId);

            var pathFile = post.PathFile;

            await CORE.Helpers.GeneralHelpers.GetFileForDownload(HttpContext, _storageCredentials, ConstantHelpers.CONTAINER_NAMES.FORUM_FILES, pathFile);
        }

        #endregion
    }
}
