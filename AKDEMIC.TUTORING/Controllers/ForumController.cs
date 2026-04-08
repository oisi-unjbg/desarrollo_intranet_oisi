using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.TUTORING.Helpers;
using AKDEMIC.TUTORING.ViewModels.ForumViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TUTORING.Controllers
{
    [Authorize]
    [Route("foro")]
    public class ForumController : BaseController
    {
        private readonly AkdemicContext _context;
        private readonly ITopicService _topicService;
        private readonly IForumService _forumService;
        private readonly IPostService _postService;
        private readonly IUserRoleService _userRoleService;

        public ForumController(AkdemicContext context,
            UserManager<ApplicationUser> userManager,
            IUserService userService,
            ITopicService topicService,
            IForumService forumService,
            IPostService postService,
            ICloudStorageService cloudStorageService,
            IUserRoleService userRoleService)
            : base(userService, cloudStorageService)
        {
            _context = context;
            _topicService = topicService;
            _forumService = forumService;
            _postService = postService;
            _userRoleService = userRoleService;
        }

        /// <summary>
        /// Obtiene la vista inicial de los foros
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public async Task<IActionResult> Index()
        {
            var userid = _userService.GetUserIdByClaim(User);
            var user = await _userService.GetWithData(userid);
            var constant_code = 0;
            var form = new Forum();
            var forumList = new List<Forum>();
            var forumViewModel = new ForumViewModel();
            if (user.UserRoles.Any(x => x.Role.Name == ConstantHelpers.ROLES.TUTORING_COORDINATOR))
            {
                constant_code = ConstantHelpers.Project.CONSTANT_CODE_FORUM_COORDINATOR;
                forumList = await _forumService.IndexForumJobExchange(userid, constant_code);
                foreach (var item in forumList)
                {
                    form = item;
                    forumViewModel.Forums.Add(form);
                }
            }
            if (user.UserRoles.Any(x => x.Role.Name == ConstantHelpers.ROLES.TUTOR))
            {
                constant_code = ConstantHelpers.Project.CONSTANT_CODE_FORUM_TUTOR;
                forumList = await _forumService.IndexForumJobExchange(userid, constant_code);
                foreach (var item in forumList)
                {
                    form = item;
                    forumViewModel.Forums.Add(form);
                }
            }

            return View(forumViewModel);
        }

        /// <summary>
        /// Obtiene la vista de la categoría de un foro
        /// </summary>
        /// <param name="id">Identificador del foro</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("categoria/{id}")]
        public async Task<IActionResult> Category(Guid id)
        {
            var categoryViewModel = new CategoryViewModel
            {
                GategoryID = id,
                Topics = await _topicService.GetCustomAllWithIncludesByForum(id)
            };
            var category = await _forumService.Get(id);
            ViewBag.CategoryId = category.Id;
            ViewBag.CategoryName = category.Name;
            return View(categoryViewModel);
        }

        /// <summary>
        /// Llena un post
        /// </summary>
        /// <param name="post">Modelo que contiene el post</param>
        [Route("FillPost")]
        public async Task FillPost(Post post)
        {
            while (post.PostCitedId.HasValue)
            {

                post.PostCited = await _postService.GetPostByPostCitedId(post.PostCitedId.Value);
                await FillPost(post.PostCited);
                return;
            }
            return;
        }

        /// <summary>
        /// Obtiene el detalle del tema según los filtros
        /// </summary>
        /// <param name="categoryId">Identificador de foro</param>
        /// <param name="topicId">Identificador del topic</param>
        /// <returns>Retorna una vista</returns>
        [Route("tema/{categoryid}/{topicid}")]
        public async Task<IActionResult> Topic(Guid categoryId, Guid topicId)
        {
            var userId = _userService.GetUserIdByClaim(User);
            var currentUser = await GetCurrentUserAsync();
            var topicViewModel = new TopicViewModel
            {
                TopicId = topicId,
                CurrentUserId = userId,
                CurrentUser = currentUser
            };

            var posts = await _postService.GetPostsByTopicIdAndForumIdNotDeleted(topicId, categoryId);

            foreach (var post in posts)
            {
                await FillPost(post);
            }

            topicViewModel.Posts = posts;
            var category = await _forumService.Get(categoryId);
            ViewBag.CategoryId = category.Id;
            ViewBag.CategoryName = category.Name;
            var topic = await _topicService.Get(topicId);
            ViewBag.TopicId = topic.Id;
            ViewBag.TopicTitle = topic.Title;
            return View(topicViewModel);
        }

        /// <summary>
        /// Obtiene la vista de categoria
        /// </summary>
        /// <param name="category">Foro</param>
        /// <param name="topic">Tema</param>
        /// <returns>Retorna una vista</returns>
        [Route("categoria/{category}/{topic}")]
        public IActionResult Topic(string category, string topic) => View();

        /// <summary>
        /// Crea un nuevo tema
        /// </summary>
        /// <param name="topicViewModel">Modelo que tiene el nuevo tema</param>
        /// <returns>Redirecciona despues de crear el tema</returns>
        [HttpPost]
        public async Task<IActionResult> CreateTopic(TopicViewModel topicViewModel)
        {
            var path = "";
            var fileName = "";
            if (topicViewModel.File != null)
            {
                var extension = Path.GetExtension(topicViewModel.File.FileName);
                fileName = Path.GetFileName(topicViewModel.File.FileName);
                var filename = $"{Guid.NewGuid().ToString()}{extension}";
                path = await _cloudStorageService.UploadFile(topicViewModel.File.OpenReadStream(),
                                                                              ConstantHelpers.CONTAINER_NAMES.FORUM_FILES,
                                                                               filename, ConstantHelpers.FileStorage.SystemFolder.TUTORING);
            }
            var userId = _userService.GetUserIdByClaim(User);
            var topic = new Topic
            {
                ForumId = topicViewModel.ForumId,
                Title = topicViewModel.Title,
                UserId = userId
            };
            await _topicService.Insert(topic);

            var post = new Post
            {
                Topic = topic,
                Message = topicViewModel.Message ?? "-",
                PathFile = path,
                FileName = fileName,
                UserId = userId,
                Level = 0
            };
            await _postService.Insert(post);
            return RedirectToAction("Topic", new { categoryId = topicViewModel.ForumId, topicId = topic.Id });
        }

        /// <summary>
        /// Crea un post para un tema
        /// </summary>
        /// <param name="postViewModel">Modelo que contiene el post</param>
        /// <returns>Redirecciona despues de crear el post</returns>
        [HttpPost("crear-post/post")]
        public async Task<IActionResult> CreatePost(PostViewModel postViewModel)
        {
            var path = "";
            var fileName = "";
            if (postViewModel.File != null)
            {
                string extension = Path.GetExtension(postViewModel.File.FileName);
                fileName = Path.GetFileName(postViewModel.File.FileName);
                string filename = $"{Guid.NewGuid().ToString()}{extension}";
                path = await _cloudStorageService.UploadFile(postViewModel.File.OpenReadStream(),
                                                                              ConstantHelpers.CONTAINER_NAMES.FORUM_FILES,
                                                                               filename, ConstantHelpers.FileStorage.SystemFolder.TUTORING);
            }

            var userId = _userService.GetUserIdByClaim(User);
            var postCited = postViewModel.PostCitedId.HasValue ?
                await _postService.Get(postViewModel.PostCitedId.Value)
                : await _postService.GetPostByTopicId(postViewModel.TopicId);

            var topic = await _topicService.Get(postViewModel.TopicId);
            var post = new Post
            {
                Topic = topic,
                PathFile = path,
                FileName = fileName,
                PostCited = postCited,
                Message = postViewModel.Message ?? "-",
                UserId = userId,
                Level = postCited.Level == 0 ? 1 : 2
            };

            await _postService.Insert(post);
            return RedirectToAction("Topic", new { categoryId = topic.ForumId, topicId = topic.Id });
        }

        /// <summary>
        /// Elimina el post
        /// </summary>
        /// <param name="id">Identificador del post</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("post/eliminar/post")]
        public async Task<IActionResult> DeletePost(Guid id)
        {
            var post = await _postService.GetWithIncludes(id);

            var firstPostForCategory = await _postService.GetPostByTopicId(post.TopicId);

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
    }
}
